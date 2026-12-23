using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebQLBH.Data;
using WebQLBH.Models;

namespace WebQLBH.Controllers;

[SessionAuthorize(QuanTri = true)]
public class PhanQuyensController : Controller
{
    private readonly AppDbContext _context;

    public PhanQuyensController(AppDbContext context)
    {
        _context = context;
    }

    private bool LaQuyenQuanTri(byte maQuyen)
        => string.Equals(_context.Quyen_CT(maQuyen)?.TenQuyen?.Trim(), PhienLamViec.TenQuyenQuanTri, StringComparison.OrdinalIgnoreCase);

    private void NapDanhSachChon()
    {
        ViewBag.Quyens = new SelectList(_context.Quyen_DS(), "MaQuyen", "TenQuyen");
        ViewBag.NhanViens = new SelectList(_context.NhanVien_DS(), "MaNV", "HoTen");
    }

    // GET: PHANQUYENS
    public IActionResult Index()
    {
        return View(_context.PhanQuyen_DS());
    }

    // GET: PHANQUYENS/Details
    public IActionResult Details(byte MaQuyen, byte MaNV)
    {
        var phanquyen = _context.PhanQuyen_CT(MaQuyen, MaNV);
        if (phanquyen == null) return NotFound();
        return View(phanquyen);
    }

    // GET: PHANQUYENS/Create
    public IActionResult Create()
    {
        NapDanhSachChon();
        return View();
    }

    // POST: PHANQUYENS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("MaQuyen,MaNV")] PhanQuyen phanquyen)
    {
        try
        {
            _context.PhanQuyen_Them(phanquyen);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Không thêm được: " + (ex.InnerException?.Message ?? ex.Message));
            NapDanhSachChon();
            return View(phanquyen);
        }
    }

    // GET: PHANQUYENS/Edit
    public IActionResult Edit(byte MaQuyen, byte MaNV)
    {
        var phanquyen = _context.PhanQuyen_CT(MaQuyen, MaNV);
        if (phanquyen == null) return NotFound();
        NapDanhSachChon();
        return View(phanquyen);
    }

    // POST: PHANQUYENS/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(byte MaQuyenCu, byte MaNVCu, [Bind("MaQuyen,MaNV")] PhanQuyen phanquyen)
    {
        if (LaQuyenQuanTri(MaQuyenCu) && (phanquyen.MaQuyen != MaQuyenCu || phanquyen.MaNV != MaNVCu)
            && _context.NhanVien_DemQuanTri() <= 1)
        {
            ModelState.AddModelError("", "Không thể đổi quyền của quản trị viên cuối cùng.");
            NapDanhSachChon();
            return View(phanquyen);
        }
        try
        {
            _context.PhanQuyen_Sua(MaQuyenCu, MaNVCu, phanquyen);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Không sửa được: " + (ex.InnerException?.Message ?? ex.Message));
            NapDanhSachChon();
            return View(phanquyen);
        }
    }

    // GET: PHANQUYENS/Delete
    public IActionResult Delete(byte MaQuyen, byte MaNV)
    {
        var phanquyen = _context.PhanQuyen_CT(MaQuyen, MaNV);
        if (phanquyen == null) return NotFound();
        return View(phanquyen);
    }

    // POST: PHANQUYENS/Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(byte MaQuyen, byte MaNV)
    {
        if (LaQuyenQuanTri(MaQuyen) && _context.NhanVien_DemQuanTri() <= 1)
        {
            TempData["Loi"] = "Không thể thu hồi quyền của quản trị viên cuối cùng.";
            return RedirectToAction(nameof(Index));
        }
        try
        {
            _context.PhanQuyen_Xoa(MaQuyen, MaNV); TempData["Thanh"] = WebQLBH.Services.LoiXoa.DaXoa("PhanQuyen");
        }
        catch (Exception ex)
        {
            // Thuong gap khi dong du lieu dang duoc bang khac tham chieu (khoa ngoai)
            TempData["Loi"] = WebQLBH.Services.LoiXoa.ThongBao(ex);
        }
        return RedirectToAction(nameof(Index));
    }
}
