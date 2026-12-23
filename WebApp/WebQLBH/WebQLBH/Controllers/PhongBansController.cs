using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebQLBH.Data;
using WebQLBH.Models;

[SessionAuthorize(QuanTri = true)]
public class PhongBansController : Controller
{
    private readonly AppDbContext _context;

    public PhongBansController(AppDbContext context)
    {
        _context = context;
    }

    // GET: PHONGBANS
    public IActionResult Index()
    {
        return View(_context.PhongBan_DS());
    }

    // GET: PHONGBANS/Details
    public IActionResult Details(byte MaPB)
    {
        var phongban = _context.PhongBan_CT(MaPB);
        if (phongban == null) return NotFound();
        return View(phongban);
    }

    // GET: PHONGBANS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: PHONGBANS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("TenPB")] PhongBan phongban)
    {
        try
        {
            _context.PhongBan_Them(phongban);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Không thêm được: " + (ex.InnerException?.Message ?? ex.Message));
            return View(phongban);
        }
    }

    // GET: PHONGBANS/Edit
    public IActionResult Edit(byte MaPB)
    {
        var phongban = _context.PhongBan_CT(MaPB);
        if (phongban == null) return NotFound();
        return View(phongban);
    }

    // POST: PHONGBANS/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit([Bind("MaPB,TenPB")] PhongBan phongban)
    {
        try
        {
            _context.PhongBan_Sua(phongban);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Không sửa được: " + (ex.InnerException?.Message ?? ex.Message));
            return View(phongban);
        }
    }

    // GET: PHONGBANS/Delete
    public IActionResult Delete(byte MaPB)
    {
        var phongban = _context.PhongBan_CT(MaPB);
        if (phongban == null) return NotFound();
        return View(phongban);
    }

    // POST: PHONGBANS/Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(byte MaPB)
    {
        try
        {
            _context.PhongBan_Xoa(MaPB); TempData["Thanh"] = WebQLBH.Services.LoiXoa.DaXoa("PhongBan");
        }
        catch (Exception ex)
        {
            // Thuong gap khi dong du lieu dang duoc bang khac tham chieu (khoa ngoai)
            TempData["Loi"] = WebQLBH.Services.LoiXoa.ThongBao(ex);
        }
        return RedirectToAction(nameof(Index));
    }
}
