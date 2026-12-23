using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebQLBH.Data;
using WebQLBH.Models;

namespace WebQLBH.Controllers;

[SessionAuthorize(QuanTri = true)]
public class QuyensController : Controller
{
    private readonly AppDbContext _context;

    public QuyensController(AppDbContext context)
    {
        _context = context;
    }

    // GET: QUYENS
    public IActionResult Index()
    {
        return View(_context.Quyen_DS());
    }

    // GET: QUYENS/Details
    public IActionResult Details(byte MaQuyen)
    {
        var quyen = _context.Quyen_CT(MaQuyen);
        if (quyen == null) return NotFound();
        return View(quyen);
    }

    // GET: QUYENS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: QUYENS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("TenQuyen,MoTa")] Quyen quyen)
    {
        try
        {
            _context.Quyen_Them(quyen);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Không thêm được: " + (ex.InnerException?.Message ?? ex.Message));
            return View(quyen);
        }
    }

    // GET: QUYENS/Edit
    public IActionResult Edit(byte MaQuyen)
    {
        var quyen = _context.Quyen_CT(MaQuyen);
        if (quyen == null) return NotFound();
        return View(quyen);
    }

    // POST: QUYENS/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit([Bind("MaQuyen,TenQuyen,MoTa")] Quyen quyen)
    {
        var goc = _context.Quyen_CT(quyen.MaQuyen);
        if (goc != null && string.Equals(goc.TenQuyen?.Trim(), PhienLamViec.TenQuyenQuanTri, StringComparison.OrdinalIgnoreCase)
            && !string.Equals(quyen.TenQuyen?.Trim(), PhienLamViec.TenQuyenQuanTri, StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError("", "Không thể đổi tên quyền \"Quản trị\": hệ thống dựa vào tên này để nhận biết quản trị viên.");
            return View(quyen);
        }
        try
        {
            _context.Quyen_Sua(quyen);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Không sửa được: " + (ex.InnerException?.Message ?? ex.Message));
            return View(quyen);
        }
    }

    // GET: QUYENS/Delete
    public IActionResult Delete(byte MaQuyen)
    {
        var quyen = _context.Quyen_CT(MaQuyen);
        if (quyen == null) return NotFound();
        return View(quyen);
    }

    // POST: QUYENS/Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(byte MaQuyen)
    {
        var q = _context.Quyen_CT(MaQuyen);
        if (q != null && string.Equals(q.TenQuyen?.Trim(), PhienLamViec.TenQuyenQuanTri, StringComparison.OrdinalIgnoreCase))
        {
            TempData["Loi"] = "Không thể xóa quyền \"Quản trị\".";
            return RedirectToAction(nameof(Index));
        }
        try
        {
            _context.Quyen_Xoa(MaQuyen); TempData["Thanh"] = WebQLBH.Services.LoiXoa.DaXoa("Quyen");
        }
        catch (Exception ex)
        {
            // Thuong gap khi dong du lieu dang duoc bang khac tham chieu (khoa ngoai)
            TempData["Loi"] = WebQLBH.Services.LoiXoa.ThongBao(ex);
        }
        return RedirectToAction(nameof(Index));
    }
}
