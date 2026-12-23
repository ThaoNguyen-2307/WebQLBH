using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using WebQLBH.Data;
using WebQLBH.Models;
using WebQLBH.Services;

namespace WebQLBH.Controllers
{
    public class TaiKhoanController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ShopData _shop;
        public TaiKhoanController(AppDbContext context, ILogger<TaiKhoanController> log) { _context = context; _shop = new ShopData(context, log); }

        private IActionResult Back(string? url) =>
            !string.IsNullOrEmpty(url) && Url.IsLocalUrl(url) ? Redirect(url) : RedirectToAction("Index", "Home");

        private IActionResult Loi(string tab, string msg, string? url)
        {
            TempData["AuthTab"] = tab; TempData["AuthError"] = msg; return Back(url);
        }

        private void LuuSession(KhachHang kh)
        {
            HttpContext.Session.SetInt32("MaKH", kh.MaKH);
            HttpContext.Session.SetString("HoTen", (kh.HoKH.Trim() + " " + kh.TenKH.Trim()).Trim());
            HttpContext.Session.SetString("TenKH", kh.TenKH.Trim());
            HttpContext.Session.SetString("DiaChi", kh.DiaChi?.Trim() ?? "");
            HttpContext.Session.SetString("MaXP", kh.MaXP?.Trim() ?? "");
            HttpContext.Session.SetString("DienThoai", kh.DienThoai?.Trim() ?? "");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult DangNhap(string tenDN, string matKhau, string? returnUrl)
        {
            var kh = string.IsNullOrWhiteSpace(tenDN) || string.IsNullOrEmpty(matKhau) ? null : _shop.DangNhap(tenDN.Trim(), matKhau);
            if (kh == null) return Loi("login", "Sai tên đăng nhập hoặc mật khẩu.", returnUrl);
            LuuSession(kh);
            return Back(returnUrl);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult DangKy(string hoKH, string tenKH, string? dienThoai, string? email, string tenDN,
            string matKhau, string nhapLai, string diaChi, string maXP, string? returnUrl)
        {
            hoKH = (hoKH ?? "").Trim(); tenKH = (tenKH ?? "").Trim(); tenDN = (tenDN ?? "").Trim(); diaChi = (diaChi ?? "").Trim();
            if (hoKH == "" || tenKH == "" || tenDN == "" || diaChi == "" || string.IsNullOrWhiteSpace(maXP))
                return Loi("signup", "Vui lòng nhập đủ các ô bắt buộc.", returnUrl);
            if (hoKH.Length > 30 || tenKH.Length > 20 || tenDN.Length > 50 || diaChi.Length > 50 || (dienThoai?.Length ?? 0) > 11 || (email?.Length ?? 0) > 40)
                return Loi("signup", "Có ô nhập quá dài (họ ≤ 30, tên ≤ 20, địa chỉ ≤ 50, điện thoại ≤ 11, email ≤ 40 ký tự).", returnUrl);
            if ((matKhau ?? "").Length < 6) return Loi("signup", "Mật khẩu cần ít nhất 6 ký tự.", returnUrl);
            if (matKhau != nhapLai) return Loi("signup", "Mật khẩu nhập lại chưa khớp.", returnUrl);
            if (_shop.TenDNDaCo(tenDN)) return Loi("signup", "Tên đăng nhập này đã có người dùng.", returnUrl);
            if (!_shop.XaPhuongHopLe(maXP)) return Loi("signup", "Xã/Phường không hợp lệ.", returnUrl);

            _context.KhachHang_Them(new KhachHang
            {
                HoKH = hoKH, TenKH = tenKH, DienThoai = string.IsNullOrWhiteSpace(dienThoai) ? null : dienThoai.Trim(),
                Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim(), DiaChi = diaChi, MaXP = maXP.Trim(),
                TenDN = tenDN, MatKhau = matKhau
            });
            var kh = _shop.DangNhap(tenDN, matKhau!);
            if (kh != null) LuuSession(kh);
            return Back(returnUrl);
        }

        // Chỉ xóa phiên của khách hàng, không đụng tới phiên nhân viên (nếu có)
        public IActionResult DangXuat()
        {
            foreach (var k in new[] { "MaKH", "HoTen", "TenKH", "DiaChi", "MaXP" }) HttpContext.Session.Remove(k);
            return RedirectToAction("Index", "Home");
        }
        // Từ trang chọn tài khoản (/Account): mở sẵn cửa sổ đăng nhập hoặc đăng ký của khách hàng
        public IActionResult MoDangNhap(string? tab)
        {
            TempData["AuthTab"] = tab == "signup" ? "signup" : "login";
            return RedirectToAction("Index", "Home");
        }

        // Ô chọn địa chỉ 2 bước: /TaiKhoan/Tinh rồi /TaiKhoan/XaPhuong?tinh=01
        public IActionResult Tinh() =>
            Json(_shop.DanhSachTinh().Select(x => new { ma = x.Ma, ten = x.Ten }));

        public IActionResult XaPhuong(string? tinh) =>
            Json(_shop.XaPhuongTheoTinh(tinh ?? "").Select(x => new { ma = x.Ma, ten = x.Ten }));

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult DatHang(string dcgh, string maXP, string items, string? dienThoai, string? thanhToan)
        {
            var maKH = HttpContext.Session.GetInt32("MaKH");
            if (maKH == null) return Json(new { ok = false, msg = "Bạn cần đăng nhập để đặt hàng." });
            dcgh = (dcgh ?? "").Trim();
            if (dcgh == "" || dcgh.Length > 50) return Json(new { ok = false, msg = "Địa chỉ giao hàng bắt buộc và tối đa 50 ký tự." });
            if (string.IsNullOrWhiteSpace(maXP) || !_shop.XaPhuongHopLe(maXP)) return Json(new { ok = false, msg = "Vui lòng chọn Xã/Phường." });

            dienThoai = (dienThoai ?? "").Trim();
            if (dienThoai.Length < 9 || dienThoai.Length > 11 || !dienThoai.All(char.IsDigit))
                return Json(new { ok = false, msg = "Số điện thoại nhận hàng gồm 9 đến 11 chữ số." });
            if (!ShopData.PhuongThucThanhToan.Contains(thanhToan ?? ""))
                return Json(new { ok = false, msg = "Vui lòng chọn phương thức thanh toán." });

            var ds = new List<(string, int)>();
            try
            {
                foreach (var e in JsonDocument.Parse(items).RootElement.EnumerateArray())
                    ds.Add((e.GetProperty("id").GetString()!.Trim(), e.GetProperty("qty").GetInt32()));
            }
            catch { return Json(new { ok = false, msg = "Dữ liệu giỏ hàng không hợp lệ." }); }

            var (ok, msg) = _shop.DatHang((short)maKH.Value, dcgh, maXP.Trim(), ds, dienThoai, thanhToan!);
            return Json(new { ok, msg });
        }

        public IActionResult DonHang()
        {
            var maKH = HttpContext.Session.GetInt32("MaKH");
            if (maKH == null) { TempData["AuthTab"] = "login"; TempData["AuthError"] = "Vui lòng đăng nhập để xem đơn hàng."; return RedirectToAction("Index", "Home"); }
            return View(_shop.DonCuaToi((short)maKH.Value));
        }

        // Xem chi tiết 1 đơn. Đơn không tồn tại hoặc không phải của bạn thì quay về danh sách.
        public IActionResult ChiTietDon(string? id)
        {
            var maKH = HttpContext.Session.GetInt32("MaKH");
            if (maKH == null) { TempData["AuthTab"] = "login"; TempData["AuthError"] = "Vui lòng đăng nhập để xem đơn hàng."; return RedirectToAction("Index", "Home"); }
            var don = string.IsNullOrWhiteSpace(id) ? null : _shop.ChiTietDon((short)maKH.Value, id);
            if (don == null) return RedirectToAction(nameof(DonHang));
            return View(don);
        }

        // Khách hủy đơn (chỉ đơn của mình và còn đang xử lý)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult HuyDon(string? id)
        {
            var maKH = HttpContext.Session.GetInt32("MaKH");
            if (maKH == null) { TempData["AuthTab"] = "login"; TempData["AuthError"] = "Vui lòng đăng nhập để hủy đơn hàng."; return RedirectToAction("Index", "Home"); }
            var (ok, msg) = _shop.HuyDon((short)maKH.Value, id ?? "");
            TempData[ok ? "HuyOk" : "HuyLoi"] = msg;
            return RedirectToAction(nameof(ChiTietDon), new { id });
        }
    }
}
