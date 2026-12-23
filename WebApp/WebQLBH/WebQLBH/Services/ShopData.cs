using System.Globalization;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WebQLBH.Data;
using WebQLBH.Models;

namespace WebQLBH.Services
{
    public class DonView
    {
        public DonBH Don { get; set; } = null!;
        public List<CTBH> Dong { get; set; } = new();
        public decimal Tong => Dong.Sum(d => d.ThanhTien);
        public string? XaPhuong { get; set; }   // tên xã/phường và tỉnh: chỉ nạp ở trang chi tiết đơn
        public string? Tinh { get; set; }
    }

    // Gom các thao tác dành cho khách mua hàng, dùng lại các hàm trong AppDbContext của bạn
    public class ShopData
    {
        private readonly AppDbContext _c;
        public ShopData(AppDbContext c) { _c = c; }

        public KhachHang? DangNhap(string tenDN, string matKhau)
        {
            var p = new[] { new SqlParameter("@TenDN", tenDN), new SqlParameter("@MatKhau", matKhau) };
            return _c.KhachHangs.FromSqlRaw("EXEC KhachHang_DangNhap @TenDN, @MatKhau", p).ToList().FirstOrDefault();
        }

        public bool TenDNDaCo(string tenDN) =>
            _c.KhachHangs.FromSqlRaw("EXEC KhachHang_DS").ToList()
              .Any(k => string.Equals(k.TenDN?.Trim(), tenDN.Trim(), StringComparison.OrdinalIgnoreCase));

        private static readonly StringComparer Vn = StringComparer.Create(new CultureInfo("vi-VN"), true);

        // Mã xã/phường có thật trong CSDL (tra đúng 1 dòng, không nạp cả bảng)
        public bool XaPhuongHopLe(string maXP)
        {
            maXP = (maXP ?? "").Trim();
            return maXP.Length == 5 && _c.XaPhuong_CT(maXP) != null;
        }

        // Bước 1 của ô chọn địa chỉ: danh sách tỉnh/thành
        public List<(string Ma, string Ten)> DanhSachTinh() =>
            _c.Tinh_DS().Select(t => (t.MaTinh.Trim(), t.TenTinh.Trim())).OrderBy(t => t.Item2, Vn).ToList();

        // Bước 2: xã/phường của tỉnh đã chọn
        public List<(string Ma, string Ten)> XaPhuongTheoTinh(string maTinh)
        {
            maTinh = (maTinh ?? "").Trim();
            return _c.XaPhuongs.FromSqlRaw("EXEC XaPhuong_DS").ToList()
                .Where(x => x.MaTinh.Trim() == maTinh)
                .Select(x => (x.MaXP.Trim(), x.TenXP.Trim()))
                .OrderBy(x => x.Item2, Vn).ToList();
        }

        public List<(string Ma, string Ten)> DanhSachXaPhuong()
        {
            var tinh = _c.Tinh_DS().ToDictionary(t => t.MaTinh.Trim(), t => t.TenTinh.Trim());
            return _c.XaPhuongs.FromSqlRaw("EXEC XaPhuong_DS").ToList()
                .Select(x => (x.MaXP.Trim(), x.TenXP.Trim() + (tinh.TryGetValue(x.MaTinh.Trim(), out var t) ? " - " + t : "")))
                .ToList();
        }

        // Tạo đơn bán hàng + chi tiết trong 1 transaction. Giá lấy từ CSDL, không tin giá từ trình duyệt.
        public static readonly string[] PhuongThucThanhToan = { "Tiền mặt", "Visa", "Thẻ ghi nợ/tín dụng", "MoMo" };

        public (bool Ok, string Msg) DatHang(short maKH, string dcgh, string maXP, List<(string Id, int Qty)> items, string dienThoai, string thanhToan)
        {
            if (items.Count == 0) return (false, "Giỏ hàng đang trống.");
            var nv = _c.NhanVien_DS().FirstOrDefault();
            if (nv == null) return (false, "Chưa có nhân viên nào trong CSDL để lập đơn. Hãy thêm 1 nhân viên.");
            using var tx = _c.Database.BeginTransaction();
            try
            {
                _c.DonBH_Them(new DonBH { NgayDat = DateTime.Now, DCGH = dcgh, MaXP = maXP, MaNV = nv.MaNV, MaKH = maKH });
                var don = _c.DonBHs.FromSqlRaw("EXEC DonBH_DS").ToList()
                    .Where(d => d.MaKH == maKH).OrderByDescending(d => d.NgayDat).ThenByDescending(d => d.MaDBH).First();
                // ghi số điện thoại nhận hàng và phương thức thanh toán của đơn (thủ tục riêng, không đổi DonBH_Them của trang quản lý)
                _c.Database.ExecuteSqlRaw("EXEC DonBH_GhiThanhToan @MaDBH, @DienThoai, @PT",
                    new SqlParameter("@MaDBH", don.MaDBH), new SqlParameter("@DienThoai", dienThoai), new SqlParameter("@PT", thanhToan));
                foreach (var (id, qty) in items)
                {
                    var sp = _c.SP_CT(id);
                    if (sp == null) { tx.Rollback(); return (false, "Có sản phẩm không còn tồn tại."); }
                    _c.CTBH_Them(new CTBH { MaDBH = don.MaDBH, MaSP = sp.MaSP.Trim(), SLB = (byte)Math.Clamp(qty, 1, 255), DGB = sp.DonGia });
                }
                tx.Commit();
                return (true, don.MaDBH.Trim());
            }
            catch (Exception ex) { tx.Rollback(); return (false, "Không đặt được hàng: " + ex.Message); }
        }

        // Chi tiết 1 đơn: chỉ tìm trong các đơn của chính khách đang đăng nhập (không xem được đơn của người khác)
        public DonView? ChiTietDon(short maKH, string maDBH)
        {
            maDBH = (maDBH ?? "").Trim();
            var d = DonCuaToi(maKH).FirstOrDefault(x => x.Don.MaDBH.Trim() == maDBH);
            if (d == null) return null;
            var xp = _c.XaPhuong_CT(d.Don.MaXP.Trim());
            d.XaPhuong = xp?.TenXP?.Trim();
            d.Tinh = xp?.Tinh?.TenTinh?.Trim();
            return d;
        }

        // Khách hủy đơn của mình (chỉ khi đơn còn đang xử lý)
        public (bool Ok, string Msg) HuyDon(short maKH, string maDBH)
        {
            maDBH = (maDBH ?? "").Trim();
            var don = string.IsNullOrEmpty(maDBH) ? null : _c.DonBH_CT(maDBH);
            if (don == null || don.MaKH != maKH) return (false, "Không tìm thấy đơn hàng.");
            if (don.DaHuy) return (false, "Đơn hàng này đã được hủy trước đó.");
            if (don.GiaiDoan != 0) return (false, "Đơn hàng đã được cửa hàng xử lý nên không thể hủy. Vui lòng liên hệ cửa hàng.");
            return _c.DonBH_Huy(maDBH, maKH) > 0
                ? (true, "Đã hủy đơn hàng " + maDBH + ".")
                : (false, "Không hủy được đơn hàng. Có thể cửa hàng vừa xử lý đơn này.");
        }

        public List<DonView> DonCuaToi(short maKH)
        {
            var ct = _c.CTBHs.FromSqlRaw("EXEC CTBH_DS").ToList();
            var ds = new List<DonView>();
            var tatCa = _c.DonBHs.FromSqlRaw("EXEC DonBH_DS").ToList();
            _c.GanTrangThaiHuy(tatCa);
            foreach (var d in tatCa.Where(x => x.MaKH == maKH).OrderByDescending(x => x.NgayDat))
            {
                var dong = ct.Where(x => x.MaDBH.Trim() == d.MaDBH.Trim()).ToList();
                foreach (var l in dong) l.SP = _c.SP_CT(l.MaSP.Trim());
                ds.Add(new DonView { Don = d, Dong = dong });
            }
            return ds;
        }
    }
}
