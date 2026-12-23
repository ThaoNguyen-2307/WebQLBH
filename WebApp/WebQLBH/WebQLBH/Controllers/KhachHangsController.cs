using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebQLBH.Data;
using WebQLBH.Models;

namespace WebQLBH.Controllers;

[SessionAuthorize]
public class KhachHangsController : Controller
{
    private readonly AppDbContext _context;

    public KhachHangsController(AppDbContext context)
    {
        _context = context;
    }

    private void NapDanhSachChon()
    {
        ViewBag.XaPhuongs = WebQLBH.Services.DanhSachChon.XaPhuong(_context);
    }

    // GET: KHACHHANGS
    public IActionResult Index()
    {
        return View(_context.KhachHang_DS());
    }

    // GET: KHACHHANGS/Details
    public IActionResult Details(short MaKH)
    {
        var khachhang = _context.KhachHang_CT(MaKH);
        if (khachhang == null) return NotFound();
        return View(khachhang);
    }

    // GET: KHACHHANGS/Create
    [SessionAuthorize(QuanTri = true)]
    public IActionResult Create()
    {
        NapDanhSachChon();
        return View();
    }

    // POST: KHACHHANGS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [SessionAuthorize(QuanTri = true)]
    public IActionResult Create([Bind("HoKH,TenKH,DienThoai,Email,DiaChi,MaXP,TenDN,MatKhau")] KhachHang khachhang)
    {
        try
        {
            _context.KhachHang_Them(khachhang);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Không thêm được: " + (ex.InnerException?.Message ?? ex.Message));
            NapDanhSachChon();
            return View(khachhang);
        }
    }

    // GET: KHACHHANGS/Edit
    [SessionAuthorize(QuanTri = true)]
    public IActionResult Edit(short MaKH)
    {
        var khachhang = _context.KhachHang_CT(MaKH);
        if (khachhang == null) return NotFound();
        NapDanhSachChon();
        return View(khachhang);
    }

    // POST: KHACHHANGS/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    [SessionAuthorize(QuanTri = true)]
    public IActionResult Edit([Bind("MaKH,HoKH,TenKH,DienThoai,Email,DiaChi,MaXP,TenDN")] KhachHang khachhang)
    {
        try
        {
            _context.KhachHang_Sua(khachhang);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Không sửa được: " + (ex.InnerException?.Message ?? ex.Message));
            NapDanhSachChon();
            return View(khachhang);
        }
    }

    // GET: KHACHHANGS/Delete
    [SessionAuthorize(QuanTri = true)]
    public IActionResult Delete(short MaKH)
    {
        var khachhang = _context.KhachHang_CT(MaKH);
        if (khachhang == null) return NotFound();
        return View(khachhang);
    }

    // POST: KHACHHANGS/Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [SessionAuthorize(QuanTri = true)]
    public IActionResult DeleteConfirmed(short MaKH)
    {
        try
        {
            _context.KhachHang_Xoa(MaKH); TempData["Thanh"] = WebQLBH.Services.LoiXoa.DaXoa("KhachHang");
        }
        catch (Exception ex)
        {
            // Thuong gap khi dong du lieu dang duoc bang khac tham chieu (khoa ngoai)
            TempData["Loi"] = WebQLBH.Services.LoiXoa.ThongBao(ex);
        }
        return RedirectToAction(nameof(Index));
    }
}
