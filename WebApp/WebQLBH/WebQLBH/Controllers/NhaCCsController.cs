using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebQLBH.Data;
using WebQLBH.Models;

namespace WebQLBH.Controllers;

[SessionAuthorize]
public class NhaCCsController : Controller
{
    private readonly AppDbContext _context;

    public NhaCCsController(AppDbContext context)
    {
        _context = context;
    }

    private void NapDanhSachChon()
    {
        ViewBag.XaPhuongs = WebQLBH.Services.DanhSachChon.XaPhuong(_context);
    }

    // GET: NHACCS
    public IActionResult Index()
    {
        return View(_context.NhaCC_DS());
    }

    // GET: NHACCS/Details
    public IActionResult Details(short MaNCC)
    {
        var nhacc = _context.NhaCC_CT(MaNCC);
        if (nhacc == null) return NotFound();
        return View(nhacc);
    }

    // GET: NHACCS/Create
    public IActionResult Create()
    {
        NapDanhSachChon();
        return View();
    }

    // POST: NHACCS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("TenNCC,DienThoai,Email,DiaChi,MaXP")] NhaCC nhacc)
    {
        try
        {
            _context.NhaCC_Them(nhacc);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Không thêm được: " + (ex.InnerException?.Message ?? ex.Message));
            NapDanhSachChon();
            return View(nhacc);
        }
    }

    // GET: NHACCS/Edit
    public IActionResult Edit(short MaNCC)
    {
        var nhacc = _context.NhaCC_CT(MaNCC);
        if (nhacc == null) return NotFound();
        NapDanhSachChon();
        return View(nhacc);
    }

    // POST: NHACCS/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit([Bind("MaNCC,TenNCC,DienThoai,Email,DiaChi,MaXP")] NhaCC nhacc)
    {
        try
        {
            _context.NhaCC_Sua(nhacc);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Không sửa được: " + (ex.InnerException?.Message ?? ex.Message));
            NapDanhSachChon();
            return View(nhacc);
        }
    }

    // GET: NHACCS/Delete
    [SessionAuthorize(QuanTri = true)]
    public IActionResult Delete(short MaNCC)
    {
        var nhacc = _context.NhaCC_CT(MaNCC);
        if (nhacc == null) return NotFound();
        return View(nhacc);
    }

    // POST: NHACCS/Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [SessionAuthorize(QuanTri = true)]
    public IActionResult DeleteConfirmed(short MaNCC)
    {
        try
        {
            _context.NhaCC_Xoa(MaNCC); TempData["Thanh"] = WebQLBH.Services.LoiXoa.DaXoa("NhaCC");
        }
        catch (Exception ex)
        {
            // Thuong gap khi dong du lieu dang duoc bang khac tham chieu (khoa ngoai)
            TempData["Loi"] = WebQLBH.Services.LoiXoa.ThongBao(ex);
        }
        return RedirectToAction(nameof(Index));
    }
}
