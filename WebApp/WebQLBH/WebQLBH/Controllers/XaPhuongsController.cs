using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebQLBH.Data;
using WebQLBH.Models;

[SessionAuthorize(QuanTri = true)]
public class XaPhuongsController : Controller
{
    private readonly AppDbContext _context;

    public XaPhuongsController(AppDbContext context)
    {
        _context = context;
    }

    private void NapDanhSachChon()
    {
        ViewBag.Tinhs = new SelectList(_context.Tinh_DS(), "MaTinh", "TenTinh");
    }

    // GET: XAPHUONGS
    public IActionResult Index()
    {
        return View(_context.XaPhuong_DS());
    }

    // GET: XAPHUONGS/Details
    public IActionResult Details(string MaXP)
    {
        var xaphuong = _context.XaPhuong_CT(MaXP);
        if (xaphuong == null) return NotFound();
        return View(xaphuong);
    }

    // GET: XAPHUONGS/Create
    public IActionResult Create()
    {
        NapDanhSachChon();
        return View();
    }

    // POST: XAPHUONGS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("TenXP,MaTinh")] XaPhuong xaphuong)
    {
        try
        {
            _context.XaPhuong_Them(xaphuong);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Không thêm được: " + (ex.InnerException?.Message ?? ex.Message));
            NapDanhSachChon();
            return View(xaphuong);
        }
    }

    // GET: XAPHUONGS/Edit
    public IActionResult Edit(string MaXP)
    {
        var xaphuong = _context.XaPhuong_CT(MaXP);
        if (xaphuong == null) return NotFound();
        NapDanhSachChon();
        return View(xaphuong);
    }

    // POST: XAPHUONGS/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit([Bind("MaXP,TenXP,MaTinh")] XaPhuong xaphuong)
    {
        try
        {
            _context.XaPhuong_Sua(xaphuong);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Không sửa được: " + (ex.InnerException?.Message ?? ex.Message));
            NapDanhSachChon();
            return View(xaphuong);
        }
    }

    // GET: XAPHUONGS/Delete
    public IActionResult Delete(string MaXP)
    {
        var xaphuong = _context.XaPhuong_CT(MaXP);
        if (xaphuong == null) return NotFound();
        return View(xaphuong);
    }

    // POST: XAPHUONGS/Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(string MaXP)
    {
        try
        {
            _context.XaPhuong_Xoa(MaXP); TempData["Thanh"] = WebQLBH.Services.LoiXoa.DaXoa("XaPhuong");
        }
        catch (Exception ex)
        {
            // Thuong gap khi dong du lieu dang duoc bang khac tham chieu (khoa ngoai)
            TempData["Loi"] = WebQLBH.Services.LoiXoa.ThongBao(ex);
        }
        return RedirectToAction(nameof(Index));
    }
}
