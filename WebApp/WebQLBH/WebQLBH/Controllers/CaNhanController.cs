using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using WebQLBH.Data;
using WebQLBH.Models;
using WebQLBH.Services;

namespace WebQLBH.Controllers
{
    // Trang cá nhân dùng chung cho khách hàng, nhân viên và quản trị viên
    public class CaNhanController : Controller
    {
        private const int ToiDaSai = 5;
        private static readonly TimeSpan ThoiGianKhoa = TimeSpan.FromMinutes(5);
        private readonly AppDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly IWebHostEnvironment _env;
        private readonly ShopData _shop;

        public CaNhanController(AppDbContext context, IMemoryCache cache, IWebHostEnvironment env)
        {
            _context = context; _cache = cache; _env = env; _shop = new ShopData(context);
        }

        // Ai đang xem: khách (MaKH) hay nhân viên/quản trị (MaNV). Có cả hai thì chọn theo ?vai=nv|kh
        private (string Loai, int Ma)? NguoiDung(string? vai)
        {
            var kh = HttpContext.Session.GetInt32("MaKH");
            var nv = HttpContext.Session.GetInt32("MaNV");
            if (vai == "nv") return nv.HasValue ? ("nv", nv.Value) : null;
            if (vai == "kh") return kh.HasValue ? ("kh", kh.Value) : null;
            if (kh.HasValue) return ("kh", kh.Value);
            if (nv.HasValue) return ("nv", nv.Value);
            return null;
        }

        private IActionResult Ve(string loai, string muc, string? tab = null) =>
            RedirectToAction(nameof(Index), new { vai = loai, muc, tab });

        public IActionResult Index(string? vai, string? muc, string? tab)
        {
            var u = NguoiDung(vai);
            if (u == null) return RedirectToAction("Index", "Account");
            var (loai, ma) = u.Value;
            muc = muc is "mat-khau" or "don-mua" ? muc : "ho-so";
            if (loai == "nv" && muc == "don-mua") muc = "ho-so";   // nhân viên không có lịch sử mua hàng

            if (loai == "nv")
            {
                // Trang này dùng khung quản lý, nên nạp thông tin như SessionAuthorize đã làm ở các trang quản lý khác
                var p = _context.NhanVien_PhienLamViec((byte)ma);
                if (p == null) return RedirectToAction("Index", "Account");
                HttpContext.Items["MaNV"] = p.MaNV; HttpContext.Items["HoTen"] = p.HoTen; HttpContext.Items["QuanTri"] = p.LaQuanTri;
                Response.Headers["Cache-Control"] = "no-store, no-cache, must-revalidate";
            }

            var vm = new HoSoViewModel
            {
                Loai = loai, Muc = muc, Tab = tab ?? "tat-ca",
                CoKH = HttpContext.Session.GetInt32("MaKH").HasValue,
                CoNV = HttpContext.Session.GetInt32("MaNV").HasValue
            };
            if (loai == "kh")
            {
                var k = _context.KhachHang_CT((short)ma);
                if (k == null) return RedirectToAction("Index", "Account");
                vm.Ho = k.HoKH.Trim(); vm.Ten = k.TenKH.Trim(); vm.TenDN = k.TenDN.Trim();
                vm.DienThoai = k.DienThoai?.Trim(); vm.Email = k.Email?.Trim(); vm.DiaChi = k.DiaChi?.Trim();
                vm.MaXP = k.MaXP?.Trim() ?? ""; vm.MaTinh = vm.MaXP.Length >= 2 ? vm.MaXP[..2] : "";
                vm.VaiTro = "Khách hàng";
                if (muc == "don-mua")
                {
                    var all = _shop.DonCuaToi((short)ma);
                    vm.Dem = new[] { all.Count, all.Count(d => d.Don.GiaiDoan == 0), all.Count(d => d.Don.GiaiDoan == 1), all.Count(d => d.Don.GiaiDoan == 2), all.Count(d => d.Don.GiaiDoan == 3) };
                    int? gd = vm.Tab switch { "dang-xu-ly" => 0, "van-chuyen" => 1, "da-giao" => 2, "da-huy" => 3, _ => null };
                    vm.Don = gd == null ? all : all.Where(d => d.Don.GiaiDoan == gd).ToList();
                }
            }
            else
            {
                var n = _context.NhanVien_CT((byte)ma);
                if (n == null) return RedirectToAction("Index", "Account");
                vm.Ho = n.HoNV.Trim(); vm.Ten = n.TenNV.Trim(); vm.TenDN = n.TenDN.Trim();
                vm.DienThoai = n.DienThoai?.Trim(); vm.Email = n.Email?.Trim();
                vm.PhongBan = _context.PhongBan_CT(n.MaPB)?.TenPB?.Trim();
                vm.VaiTro = _context.NhanVien_PhienLamViec(n.MaNV)?.LaQuanTri == true ? "Quản trị viên" : "Nhân viên";
            }
            var anh = AnhDaiDien.Tim(_env, loai, ma);
            vm.CoAnh = anh != null;
            if (anh != null) vm.AnhV = System.IO.File.GetLastWriteTimeUtc(anh).Ticks;
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult CapNhat(string loai, string ho, string ten, string? dienThoai, string? email, string? diaChi, string? maXP)
        {
            var u = NguoiDung(loai);
            if (u == null) return RedirectToAction("Index", "Account");
            ho = (ho ?? "").Trim(); ten = (ten ?? "").Trim(); dienThoai = dienThoai?.Trim(); email = email?.Trim(); diaChi = diaChi?.Trim();

            string? loi = null;
            if (ho == "" || ten == "") loi = "Vui lòng nhập họ và tên.";
            else if (ho.Length > 30 || ten.Length > 20) loi = "Họ tối đa 30 ký tự, tên tối đa 20 ký tự.";
            else if (!string.IsNullOrEmpty(dienThoai) && (dienThoai.Length > 11 || !dienThoai.All(char.IsDigit))) loi = "Số điện thoại chỉ gồm chữ số (tối đa 11 số).";
            else if (!string.IsNullOrEmpty(email) && (email.Length > 40 || !email.Contains('@'))) loi = "Email không hợp lệ (tối đa 40 ký tự).";
            else if (u.Value.Loai == "kh")
            {
                if (string.IsNullOrEmpty(diaChi) || diaChi.Length > 50) loi = "Địa chỉ bắt buộc, tối đa 50 ký tự.";
                else if (string.IsNullOrWhiteSpace(maXP) || !_shop.XaPhuongHopLe(maXP)) loi = "Vui lòng chọn Tỉnh/Thành và Xã/Phường.";
            }
            else if (string.IsNullOrEmpty(dienThoai) || string.IsNullOrEmpty(email)) loi = "Nhân viên cần nhập số điện thoại và email.";
            if (loi != null) { TempData["HoSoLoi"] = loi; return Ve(u.Value.Loai, "ho-so"); }

            if (u.Value.Loai == "kh")
            {
                var k = _context.KhachHang_CT((short)u.Value.Ma);
                if (k == null) return RedirectToAction("Index", "Account");
                k.HoKH = ho; k.TenKH = ten; k.DienThoai = string.IsNullOrEmpty(dienThoai) ? null : dienThoai;
                k.Email = string.IsNullOrEmpty(email) ? null : email; k.DiaChi = diaChi!; k.MaXP = maXP!.Trim(); k.MatKhau = null;   // null = giữ mật khẩu cũ
                _context.KhachHang_Sua(k);
                HttpContext.Session.SetString("HoTen", (ho + " " + ten).Trim());
                HttpContext.Session.SetString("TenKH", ten);
                HttpContext.Session.SetString("DiaChi", diaChi!);
                HttpContext.Session.SetString("MaXP", maXP.Trim());
                HttpContext.Session.SetString("DienThoai", k.DienThoai ?? "");
            }
            else
            {
                var n = _context.NhanVien_CT((byte)u.Value.Ma);
                if (n == null) return RedirectToAction("Index", "Account");
                n.HoNV = ho; n.TenNV = ten; n.DienThoai = dienThoai!; n.Email = email!; n.MatKhau = null;
                _context.NhanVien_Sua(n);
                HttpContext.Session.SetString("DisplayName", (ho + " " + ten).Trim());
            }
            TempData["HoSoThanh"] = "Đã lưu thông tin cá nhân.";
            return Ve(u.Value.Loai, "ho-so");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult DoiAnh(string loai, IFormFile? anh)
        {
            var u = NguoiDung(loai);
            if (u == null) return RedirectToAction("Index", "Account");
            if (anh == null || anh.Length == 0) { TempData["HoSoLoi"] = "Hãy chọn một ảnh."; return Ve(u.Value.Loai, "ho-so"); }
            var (ok, msg, ten) = AnhDaiDien.Luu(_env, u.Value.Loai, u.Value.Ma, anh);
            if (!ok) { TempData["HoSoLoi"] = msg; return Ve(u.Value.Loai, "ho-so"); }
            GhiAnhNV(u.Value, ten);
            TempData["HoSoThanh"] = "Đã đổi ảnh đại diện.";
            return Ve(u.Value.Loai, "ho-so");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult XoaAnh(string loai)
        {
            var u = NguoiDung(loai);
            if (u == null) return RedirectToAction("Index", "Account");
            AnhDaiDien.Xoa(_env, u.Value.Loai, u.Value.Ma);
            GhiAnhNV(u.Value, null);
            TempData["HoSoThanh"] = "Đã xóa ảnh đại diện.";
            return Ve(u.Value.Loai, "ho-so");
        }

        // Nhân viên có sẵn cột AnhNV: ghi tên file vào đó để các trang quản lý cũng thấy
        private void GhiAnhNV((string Loai, int Ma) u, string? ten)
        {
            if (u.Loai != "nv") return;
            var n = _context.NhanVien_CT((byte)u.Ma);
            if (n == null) return;
            n.AnhNV = ten; n.MatKhau = null;
            _context.NhanVien_Sua(n);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult DoiMatKhau(string loai, string? cu, string? moi, string? nhapLai)
        {
            var u = NguoiDung(loai);
            if (u == null) return RedirectToAction("Index", "Account");
            var khoa = $"dmk:{u.Value.Loai}:{u.Value.Ma}";
            string? loi = null;
            if (_cache.TryGetValue(khoa, out int daSai) && daSai >= ToiDaSai) loi = "Bạn đã nhập sai mật khẩu hiện tại nhiều lần. Vui lòng thử lại sau 5 phút.";
            else if (string.IsNullOrEmpty(cu) || string.IsNullOrEmpty(moi) || string.IsNullOrEmpty(nhapLai)) loi = "Vui lòng nhập đủ các ô.";
            else if (moi.Length < 6 || moi.Length > 50) loi = "Mật khẩu mới cần từ 6 đến 50 ký tự.";
            else if (moi != nhapLai) loi = "Mật khẩu nhập lại chưa khớp.";
            else if (moi == cu) loi = "Mật khẩu mới phải khác mật khẩu hiện tại.";
            if (loi != null) { TempData["HoSoLoi"] = loi; return Ve(u.Value.Loai, "mat-khau"); }

            int dong;
            if (cu!.Length > 50) dong = 0;
            else if (u.Value.Loai == "kh") dong = _context.KhachHang_DoiMatKhau((short)u.Value.Ma, cu, moi!);
            else
            {
                var n = _context.NhanVien_CT((byte)u.Value.Ma);
                dong = n == null ? 0 : _context.NhanVien_DoiMatKhau(n.TenDN.Trim(), cu, moi!);
            }
            if (dong == 0)
            {
                _cache.TryGetValue(khoa, out int sai);
                _cache.Set(khoa, sai + 1, ThoiGianKhoa);
                TempData["HoSoLoi"] = "Mật khẩu hiện tại chưa đúng.";
                return Ve(u.Value.Loai, "mat-khau");
            }
            _cache.Remove(khoa);
            TempData["HoSoThanh"] = "Đã đổi mật khẩu thành công. Lần đăng nhập sau hãy dùng mật khẩu mới.";
            return Ve(u.Value.Loai, "mat-khau");
        }

        // Ảnh đại diện của chính người đang đăng nhập (không có tham số mã nên không xem được ảnh người khác)
        public IActionResult Anh(string? vai)
        {
            var u = NguoiDung(vai);
            if (u == null) return NotFound();
            var f = AnhDaiDien.Tim(_env, u.Value.Loai, u.Value.Ma);
            if (f == null) return NotFound();
            Response.Headers.CacheControl = "private, max-age=0, must-revalidate";
            return PhysicalFile(f, AnhDaiDien.Mime(f), new DateTimeOffset(System.IO.File.GetLastWriteTimeUtc(f)), null);
        }
    }
}
