using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebQLBH.Data;
using WebQLBH.Models;

namespace WebQLBH.Controllers;

[SessionAuthorize]
public class CTMHsController : Controller
{
    private readonly AppDbContext _context;

    public CTMHsController(AppDbContext context)
    {
        _context = context;
    }

    private void NapDanhSachChon()
    {
        ViewBag.DonMHs = new SelectList(_context.DonMH_DS(), "MaDMH", "MaDMH");
        ViewBag.SanPhams = new SelectList(_context.SP_DS(), "MaSP", "TenSanPham");
    }

    // GET: CTMHS
    public IActionResult Index()
    {
        return View(_context.CTMH_DS());
    }

    // GET: CTMHS/Details
    public IActionResult Details(string MaDMH, string MaSP)
    {
        var ctmh = _context.CTMH_CT(MaDMH, MaSP);
        if (ctmh == null) return NotFound();
        return View(ctmh);
    }

    // GET: CTMHS/Create
    public IActionResult Create()
    {
        NapDanhSachChon();
        return View(new CTMH { SLM = 1 });  // mac dinh so luong mua la 1
    }

    // POST: CTMHS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("MaDMH,MaSP,SLM,DGM")] CTMH ctmh)
    {
        try
        {
            _context.CTMH_Them(ctmh);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Không thêm được: " + (ex.InnerException?.Message ?? ex.Message));
            NapDanhSachChon();
            return View(ctmh);
        }
    }

    // GET: CTMHS/Edit
    public IActionResult Edit(string MaDMH, string MaSP)
    {
        var ctmh = _context.CTMH_CT(MaDMH, MaSP);
        if (ctmh == null) return NotFound();
        NapDanhSachChon();
        return View(ctmh);
    }

    // POST: CTMHS/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(string MaDMHCu, string MaSPCu, [Bind("MaDMH,MaSP,SLM,DGM")] CTMH ctmh)
    {
        try
        {
            _context.CTMH_Sua(MaDMHCu, MaSPCu, ctmh);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Không sửa được: " + (ex.InnerException?.Message ?? ex.Message));
            NapDanhSachChon();
            return View(ctmh);
        }
    }

    // GET: CTMHS/Delete
    [SessionAuthorize(QuanTri = true)]
    public IActionResult Delete(string MaDMH, string MaSP)
    {
        var ctmh = _context.CTMH_CT(MaDMH, MaSP);
        if (ctmh == null) return NotFound();
        return View(ctmh);
    }

    // POST: CTMHS/Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [SessionAuthorize(QuanTri = true)]
    public IActionResult DeleteConfirmed(string MaDMH, string MaSP)
    {
        try
        {
            _context.CTMH_Xoa(MaDMH, MaSP); TempData["Thanh"] = WebQLBH.Services.LoiXoa.DaXoa("CTMH");
        }
        catch (Exception ex)
        {
            // Thuong gap khi dong du lieu dang duoc bang khac tham chieu (khoa ngoai)
            TempData["Loi"] = WebQLBH.Services.LoiXoa.ThongBao(ex);
        }
        return RedirectToAction(nameof(Index));
    }
}
