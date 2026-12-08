using Microsoft.AspNetCore.Mvc;
using WebQLBH.Data;

namespace WebQLBH.Controllers;

// Trang "Tổng quan" - nơi vào sau khi đăng nhập (nhân viên và quản trị đều vào được)
[SessionAuthorize]
public class AdminController : Controller
{
    private readonly AppDbContext _context;
    public AdminController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        ViewBag.SoSP = _context.SP_DS().Count;
        ViewBag.SoDonBH = _context.DonBH_DS().Count;
        ViewBag.SoDonMH = _context.DonMH_DS().Count;
        ViewBag.SoKH = _context.KhachHang_DS().Count;
        ViewBag.SoNV = PhienLamViec.LaQuanTri(HttpContext) ? _context.NhanVien_DS().Count : (int?)null;
        ViewBag.DonGanDay = _context.DonBH_DS().OrderByDescending(d => d.NgayDat).Take(5).ToList();
        return View();
    }
}
