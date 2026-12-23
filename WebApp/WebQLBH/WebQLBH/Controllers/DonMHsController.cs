using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebQLBH.Data;
using WebQLBH.Models;

namespace WebQLBH.Controllers;

[SessionAuthorize]
public class DonMHsController : Controller
{
    private readonly AppDbContext _context;

    public DonMHsController(AppDbContext context)
    {
        _context = context;
    }

    // Nhân viên (không phải quản trị) luôn là người đang đăng nhập: không cho sửa/giả mạo người lập đơn
    private void ApDungNhanVienLap(DonMH d, bool laDonMoi)
    {
        if (PhienLamViec.LaQuanTri(HttpContext)) return;
        if (laDonMoi) { d.MaNV = PhienLamViec.MaNV(HttpContext); return; }
        var goc = _context.DonMH_CT(d.MaDMH);
        if (goc != null) d.MaNV = goc.MaNV;
    }

    private void NapDanhSachChon()
    {
        ViewBag.NhanViens = new SelectList(_context.NhanVien_DS(), "MaNV", "HoTen");
        ViewBag.NhaCCs = new SelectList(_context.NhaCC_DS(), "MaNCC", "TenNCC");
    }

    // GET: DONMHS
    public IActionResult Index()
    {
        return View(_context.DonMH_DS());
    }

    // GET: DONMHS/Details
    public IActionResult Details(string MaDMH)
    {
        var donmh = _context.DonMH_CT(MaDMH);
        if (donmh == null) return NotFound();
        return View(donmh);
    }

    // GET: DONMHS/Create
    public IActionResult Create()
    {
        NapDanhSachChon();
        return View(new DonMH { NgayDat = DateTime.Now });  // mac dinh ngay dat la hom nay
    }

    // POST: DONMHS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("NgayDat,NgayGiao,MaNV,MaNCC")] DonMH donmh)
    {
        try
        {
            ApDungNhanVienLap(donmh, true);
            _context.DonMH_Them(donmh);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Không thêm được: " + (ex.InnerException?.Message ?? ex.Message));
            NapDanhSachChon();
            return View(donmh);
        }
    }

    // GET: DONMHS/Edit
    public IActionResult Edit(string MaDMH)
    {
        var donmh = _context.DonMH_CT(MaDMH);
        if (donmh == null) return NotFound();
        NapDanhSachChon();
        return View(donmh);
    }

    // POST: DONMHS/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit([Bind("MaDMH,NgayDat,NgayGiao,MaNV,MaNCC")] DonMH donmh)
    {
        try
        {
            ApDungNhanVienLap(donmh, false);
            _context.DonMH_Sua(donmh);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Không sửa được: " + (ex.InnerException?.Message ?? ex.Message));
            NapDanhSachChon();
            return View(donmh);
        }
    }

    // GET: DONMHS/Delete
    [SessionAuthorize(QuanTri = true)]
    public IActionResult Delete(string MaDMH)
    {
        var donmh = _context.DonMH_CT(MaDMH);
        if (donmh == null) return NotFound();
        return View(donmh);
    }

    // POST: DONMHS/Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [SessionAuthorize(QuanTri = true)]
    public IActionResult DeleteConfirmed(string MaDMH)
    {
        try
        {
            _context.DonMH_Xoa(MaDMH); TempData["Thanh"] = WebQLBH.Services.LoiXoa.DaXoa("DonMH");
        }
        catch (Exception ex)
        {
            // Thuong gap khi dong du lieu dang duoc bang khac tham chieu (khoa ngoai)
            TempData["Loi"] = WebQLBH.Services.LoiXoa.ThongBao(ex);
        }
        return RedirectToAction(nameof(Index));
    }
}
