using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using WebQLBH.Data;

// Ba cửa vào: /Account (trang chọn) -> khách hàng (cửa sổ trên trang cửa hàng),
//             /Account/Login (nhân viên), /Account/QuanTri (quản trị)
public class AccountController : Controller
{
    private const int ToiDaSaiLienTiep = 5;                       // sai quá 5 lần thì khóa tạm
    private static readonly TimeSpan ThoiGianKhoa = TimeSpan.FromMinutes(5);

    private readonly AppDbContext _context;
    private readonly IMemoryCache _cache;
    public AccountController(AppDbContext context, IMemoryCache cache)
    {
        _context = context;
        _cache = cache;
    }

    // Trang đệm: 3 thẻ Khách hàng / Nhân viên / Quản trị viên
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        return HienTrangDangNhap(false, returnUrl);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(string? TenDN, string? MatKhau, string? returnUrl = null)
    {
        return XuLyDangNhap(false, TenDN, MatKhau, returnUrl);
    }

    [HttpGet]
    public IActionResult QuanTri(string? returnUrl = null)
    {
        return HienTrangDangNhap(true, returnUrl);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult QuanTri(string? TenDN, string? MatKhau, string? returnUrl = null)
    {
        return XuLyDangNhap(true, TenDN, MatKhau, returnUrl);
    }

    // Đăng xuất bằng POST + mã chống giả mạo, để trang web khác không tự đăng xuất được người dùng
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        SessionAuthorizeAttribute.XoaPhien(HttpContext);   // chỉ xóa phiên nhân viên, giữ phiên khách hàng
        return RedirectToAction("Index");
    }

    // Nhân viên / quản trị tự đổi mật khẩu của chính mình
    [SessionAuthorize]
    [HttpGet]
    public IActionResult DoiMatKhau()
    {
        return View();
    }

    [SessionAuthorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult DoiMatKhau(string? MatKhauCu, string? MatKhauMoi, string? NhapLai)
    {
        var maNV = PhienLamViec.MaNV(HttpContext);
        var tenDN = HttpContext.Session.GetString("Username") ?? "";   // do SessionAuthorize nạp mới từ CSDL
        var khoa = $"dmk:{maNV}";

        if (_cache.TryGetValue(khoa, out int daSai) && daSai >= ToiDaSaiLienTiep)
        {
            ModelState.AddModelError(string.Empty, "Bạn đã nhập sai mật khẩu hiện tại nhiều lần. Vui lòng thử lại sau 5 phút.");
            return View();
        }
        if (string.IsNullOrEmpty(MatKhauCu) || string.IsNullOrEmpty(MatKhauMoi) || string.IsNullOrEmpty(NhapLai))
        {
            ModelState.AddModelError(string.Empty, "Vui lòng nhập đủ các ô.");
            return View();
        }
        if (MatKhauMoi.Length < 6 || MatKhauMoi.Length > 50)
        {
            ModelState.AddModelError(string.Empty, "Mật khẩu mới cần từ 6 đến 50 ký tự.");
            return View();
        }
        if (MatKhauMoi != NhapLai)
        {
            ModelState.AddModelError(string.Empty, "Mật khẩu nhập lại chưa khớp.");
            return View();
        }
        if (MatKhauMoi == MatKhauCu)
        {
            ModelState.AddModelError(string.Empty, "Mật khẩu mới phải khác mật khẩu hiện tại.");
            return View();
        }
        if (MatKhauCu.Length > 50 || _context.NhanVien_DoiMatKhau(tenDN, MatKhauCu, MatKhauMoi) == 0)
        {
            _cache.TryGetValue(khoa, out int sai);
            _cache.Set(khoa, sai + 1, ThoiGianKhoa);
            ModelState.AddModelError(string.Empty, "Mật khẩu hiện tại chưa đúng.");
            return View();
        }

        _cache.Remove(khoa);
        TempData["Thanh"] = "Đã đổi mật khẩu thành công. Lần đăng nhập sau hãy dùng mật khẩu mới.";
        return RedirectToAction("DoiMatKhau");
    }

    public IActionResult AccessDenied()
    {
        return View();
    }

    // ---------------------------------------------------------------
    private IActionResult HienTrangDangNhap(bool quanTri, string? returnUrl)
    {
        // Đã đăng nhập hợp lệ thì vào thẳng trang quản lý
        if (HttpContext.Session.GetInt32("MaNV") is int ma && ma >= 1 && ma <= 255)
        {
            var p = _context.NhanVien_PhienLamViec((byte)ma);
            if (p != null && (!quanTri || p.LaQuanTri))
                return RedirectToAction("Index", "Admin");
        }
        ViewData["ReturnUrl"] = returnUrl;
        ViewData["QuanTri"] = quanTri;
        return View("DangNhap");
    }

    private IActionResult XuLyDangNhap(bool quanTri, string? tenDN, string? matKhau, string? returnUrl)
    {
        tenDN = (tenDN ?? "").Trim();
        var khoa = $"dn:{HttpContext.Connection.RemoteIpAddress}:{tenDN.ToLowerInvariant()}";

        if (_cache.TryGetValue(khoa, out int daSai) && daSai >= ToiDaSaiLienTiep)
            return BaoLoi(quanTri, returnUrl, "Bạn đã nhập sai nhiều lần. Vui lòng thử lại sau 5 phút.");

        byte maNV = 0;
        if (tenDN.Length > 0 && tenDN.Length <= 50 && !string.IsNullOrEmpty(matKhau) && matKhau.Length <= 50)
            maNV = _context.NhanVien_DangNhap(tenDN, matKhau);

        var p = maNV == 0 ? null : _context.NhanVien_PhienLamViec(maNV);
        if (p == null)
        {
            _cache.TryGetValue(khoa, out int sai);
            _cache.Set(khoa, sai + 1, ThoiGianKhoa);
            return BaoLoi(quanTri, returnUrl, "Sai tên đăng nhập hoặc mật khẩu.");
        }

        // Đúng mật khẩu nhưng vào nhầm cửa
        if (quanTri && !p.LaQuanTri)
            return BaoLoi(quanTri, returnUrl, "Tài khoản này không có quyền quản trị. Nhân viên vui lòng đăng nhập ở trang Nhân viên.");
        if (!quanTri && p.LaQuanTri)
            return BaoLoi(quanTri, returnUrl, "Đây là tài khoản quản trị. Vui lòng đăng nhập ở trang Quản trị.");

        _cache.Remove(khoa);
        HttpContext.Session.SetInt32("MaNV", p.MaNV);
        HttpContext.Session.SetString("Username", p.TenDN);
        HttpContext.Session.SetString("DisplayName", p.HoTen);
        HttpContext.Session.SetString("VaiTro", p.LaQuanTri ? "QuanTri" : "NhanVien");

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);
        return RedirectToAction("Index", "Admin");
    }

    private IActionResult BaoLoi(bool quanTri, string? returnUrl, string thongBao)
    {
        ModelState.AddModelError(string.Empty, thongBao);
        ViewData["ReturnUrl"] = returnUrl;
        ViewData["QuanTri"] = quanTri;
        return View("DangNhap");
    }
}
