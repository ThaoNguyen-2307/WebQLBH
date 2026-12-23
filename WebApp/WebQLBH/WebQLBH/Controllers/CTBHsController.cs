using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebQLBH.Data;
using WebQLBH.Models;

namespace WebQLBH.Controllers;

[SessionAuthorize]
public class CTBHsController : Controller
{
    private readonly AppDbContext _context;

    public CTBHsController(AppDbContext context)
    {
        _context = context;
    }

    private void NapDanhSachChon()
    {
        ViewBag.DonBHs = new SelectList(_context.DonBH_DS(), "MaDBH", "MaDBH");
        ViewBag.SanPhams = new SelectList(_context.SP_DS(), "MaSP", "TenSanPham");
    }

    // GET: CTBHS
    public IActionResult Index()
    {
        return View(_context.CTBH_DS());
    }

    // GET: CTBHS/Details
    public IActionResult Details(string MaDBH, string MaSP)
    {
        var ctbh = _context.CTBH_CT(MaDBH, MaSP);
        if (ctbh == null) return NotFound();
        return View(ctbh);
    }

    // GET: CTBHS/Create
    public IActionResult Create()
    {
        NapDanhSachChon();
        return View(new CTBH { SLB = 1 });  // mac dinh so luong ban la 1
    }

    // POST: CTBHS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("MaDBH,MaSP,SLB,DGB")] CTBH ctbh)
    {
        try
        {
            _context.CTBH_Them(ctbh);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Không thêm được: " + (ex.InnerException?.Message ?? ex.Message));
            NapDanhSachChon();
            return View(ctbh);
        }
    }

    // GET: CTBHS/Edit
    public IActionResult Edit(string MaDBH, string MaSP)
    {
        var ctbh = _context.CTBH_CT(MaDBH, MaSP);
        if (ctbh == null) return NotFound();
        NapDanhSachChon();
        return View(ctbh);
    }

    // POST: CTBHS/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(string MaDBHCu, string MaSPCu, [Bind("MaDBH,MaSP,SLB,DGB")] CTBH ctbh)
    {
        try
        {
            _context.CTBH_Sua(MaDBHCu, MaSPCu, ctbh);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Không sửa được: " + (ex.InnerException?.Message ?? ex.Message));
            NapDanhSachChon();
            return View(ctbh);
        }
    }

    // GET: CTBHS/Delete
    [SessionAuthorize(QuanTri = true)]
    public IActionResult Delete(string MaDBH, string MaSP)
    {
        var ctbh = _context.CTBH_CT(MaDBH, MaSP);
        if (ctbh == null) return NotFound();
        return View(ctbh);
    }

    // POST: CTBHS/Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [SessionAuthorize(QuanTri = true)]
    public IActionResult DeleteConfirmed(string MaDBH, string MaSP)
    {
        try
        {
            _context.CTBH_Xoa(MaDBH, MaSP); TempData["Thanh"] = WebQLBH.Services.LoiXoa.DaXoa("CTBH");
        }
        catch (Exception ex)
        {
            // Thuong gap khi dong du lieu dang duoc bang khac tham chieu (khoa ngoai)
            TempData["Loi"] = WebQLBH.Services.LoiXoa.ThongBao(ex);
        }
        return RedirectToAction(nameof(Index));
    }
}
