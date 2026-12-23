using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebQLBH.Data;
using WebQLBH.Models;

[SessionAuthorize(QuanTri = true)]
public class NhanViensController : Controller
{
    private readonly AppDbContext _context;

    public NhanViensController(AppDbContext context)
    {
        _context = context;
    }

    private void NapDanhSachChon()
    {
        ViewBag.PhongBans = new SelectList(_context.PhongBan_DS(), "MaPB", "TenPB");
    }

    // GET: NHANVIENS
    public IActionResult Index()
    {
        return View(_context.NhanVien_DS());
    }

    // GET: NHANVIENS/Details
    public IActionResult Details(byte MaNV)
    {
        var nhanvien = _context.NhanVien_CT(MaNV);
        if (nhanvien == null) return NotFound();
        return View(nhanvien);
    }

    // GET: NHANVIENS/Create
    public IActionResult Create()
    {
        NapDanhSachChon();
        return View();
    }

    // POST: NHANVIENS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("HoNV,TenNV,DienThoai,Email,TenDN,MatKhau,AnhNV,MaPB")] NhanVien nhanvien)
    {
        try
        {
            _context.NhanVien_Them(nhanvien);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Không thêm được: " + (ex.InnerException?.Message ?? ex.Message));
            NapDanhSachChon();
            return View(nhanvien);
        }
    }

    // GET: NHANVIENS/Edit
    public IActionResult Edit(byte MaNV)
    {
        var nhanvien = _context.NhanVien_CT(MaNV);
        if (nhanvien == null) return NotFound();
        NapDanhSachChon();
        return View(nhanvien);
    }

    // POST: NHANVIENS/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit([Bind("MaNV,HoNV,TenNV,DienThoai,Email,TenDN,MatKhau,AnhNV,MaPB")] NhanVien nhanvien)
    {
        try
        {
            _context.NhanVien_Sua(nhanvien);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Không sửa được: " + (ex.InnerException?.Message ?? ex.Message));
            NapDanhSachChon();
            return View(nhanvien);
        }
    }

    // GET: NHANVIENS/Delete
    public IActionResult Delete(byte MaNV)
    {
        var nhanvien = _context.NhanVien_CT(MaNV);
        if (nhanvien == null) return NotFound();
        return View(nhanvien);
    }

    // POST: NHANVIENS/Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(byte MaNV)
    {
        if (MaNV == PhienLamViec.MaNV(HttpContext))
        {
            TempData["Loi"] = "Không thể xóa tài khoản bạn đang đăng nhập.";
            return RedirectToAction(nameof(Index));
        }
        var dich = _context.NhanVien_PhienLamViec(MaNV);
        if (dich != null && dich.LaQuanTri && _context.NhanVien_DemQuanTri() <= 1)
        {
            TempData["Loi"] = "Không thể xóa quản trị viên cuối cùng của hệ thống.";
            return RedirectToAction(nameof(Index));
        }
        try
        {
            _context.NhanVien_Xoa(MaNV); TempData["Thanh"] = WebQLBH.Services.LoiXoa.DaXoa("NhanVien");
        }
        catch (Exception ex)
        {
            // Thuong gap khi dong du lieu dang duoc bang khac tham chieu (khoa ngoai)
            TempData["Loi"] = WebQLBH.Services.LoiXoa.ThongBao(ex);
        }
        return RedirectToAction(nameof(Index));
    }

    // Quản trị đặt lại mật khẩu nhân viên về mặc định (bằng tên đăng nhập)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ResetMatKhau(byte MaNV)
    {
        var nv = _context.NhanVien_CT(MaNV);
        if (nv == null) return NotFound();
        _context.NhanVien_ResetMatKhau(nv.TenDN);
        TempData["Thanh"] = "Đã đặt lại mật khẩu của " + nv.HoTen + " về mặc định (bằng tên đăng nhập).";
        return RedirectToAction(nameof(Index));
    }
}
