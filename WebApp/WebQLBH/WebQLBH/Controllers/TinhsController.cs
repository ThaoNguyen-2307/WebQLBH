using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebQLBH.Data;
using WebQLBH.Models;

[SessionAuthorize(QuanTri = true)]
public class TinhsController : Controller
{
    private readonly AppDbContext _context;

    public TinhsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: TINHS
    public IActionResult Index()
    {
        return View(_context.Tinh_DS());
    }

    // GET: TINHS/Details
    public IActionResult Details(string MaTinh)
    {
        var tinh = _context.Tinh_CT(MaTinh);
        if (tinh == null) return NotFound();
        return View(tinh);
    }

    // GET: TINHS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: TINHS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("TenTinh")] Tinh tinh)
    {
        try
        {
            _context.Tinh_Them(tinh);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Không thêm được: " + (ex.InnerException?.Message ?? ex.Message));
            return View(tinh);
        }
    }

    // GET: TINHS/Edit
    public IActionResult Edit(string MaTinh)
    {
        var tinh = _context.Tinh_CT(MaTinh);
        if (tinh == null) return NotFound();
        return View(tinh);
    }

    // POST: TINHS/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit([Bind("MaTinh,TenTinh")] Tinh tinh)
    {
        try
        {
            _context.Tinh_Sua(tinh);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Không sửa được: " + (ex.InnerException?.Message ?? ex.Message));
            return View(tinh);
        }
    }

    // GET: TINHS/Delete
    public IActionResult Delete(string MaTinh)
    {
        var tinh = _context.Tinh_CT(MaTinh);
        if (tinh == null) return NotFound();
        return View(tinh);
    }

    // POST: TINHS/Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(string MaTinh)
    {
        try
        {
            _context.Tinh_Xoa(MaTinh); TempData["Thanh"] = WebQLBH.Services.LoiXoa.DaXoa("Tinh");
        }
        catch (Exception ex)
        {
            // Thuong gap khi dong du lieu dang duoc bang khac tham chieu (khoa ngoai)
            TempData["Loi"] = WebQLBH.Services.LoiXoa.ThongBao(ex);
        }
        return RedirectToAction(nameof(Index));
    }
}
