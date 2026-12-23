using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebQLBH.Data;
using WebQLBH.Models;

namespace WebQLBH.Controllers;

[SessionAuthorize]
public class DonBHsController : Controller
{
    private readonly AppDbContext _context;

    public DonBHsController(AppDbContext context)
    {
        _context = context;
    }

    // Nhân viên (không phải quản trị) luôn là người đang đăng nhập: không cho sửa/giả mạo người lập đơn
    private void ApDungNhanVienLap(DonBH d, bool laDonMoi)
    {
        if (PhienLamViec.LaQuanTri(HttpContext)) return;
        if (laDonMoi) { d.MaNV = PhienLamViec.MaNV(HttpContext); return; }
        var goc = _context.DonBH_CT(d.MaDBH);
        if (goc != null) d.MaNV = goc.MaNV;
    }

    private void NapDanhSachChon()
    {
        ViewBag.XaPhuongs = WebQLBH.Services.DanhSachChon.XaPhuong(_context);
        ViewBag.NhanViens = new SelectList(_context.NhanVien_DS(), "MaNV", "HoTen");
        ViewBag.KhachHangs = new SelectList(_context.KhachHang_DS(), "MaKH", "HoTen");
    }

    // GET: DONBHS
    public IActionResult Index()
    {
        return View(_context.DonBH_DS());
    }

    // GET: DONBHS/Details
    public IActionResult Details(string MaDBH)
    {
        var donbh = _context.DonBH_CT(MaDBH);
        if (donbh == null) return NotFound();
        return View(donbh);
    }

    // GET: DONBHS/Create
    public IActionResult Create()
    {
        NapDanhSachChon();
        return View(new DonBH { NgayDat = DateTime.Now });  // mac dinh ngay dat la hom nay
    }

    // POST: DONBHS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("NgayDat,NgayGiao,DCGH,MaXP,MaNV,MaKH")] DonBH donbh)
    {
        try
        {
            ApDungNhanVienLap(donbh, true);
            _context.DonBH_Them(donbh);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Không thêm được: " + (ex.InnerException?.Message ?? ex.Message));
            NapDanhSachChon();
            return View(donbh);
        }
    }

    // GET: DONBHS/Edit
    public IActionResult Edit(string MaDBH)
    {
        var donbh = _context.DonBH_CT(MaDBH);
        if (donbh == null) return NotFound();
        if (donbh.DaHuy)
        {
            TempData["Loi"] = "Đơn hàng này khách đã hủy nên không thể sửa.";
            return RedirectToAction(nameof(Index));
        }
        NapDanhSachChon();
        return View(donbh);
    }

    // POST: DONBHS/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit([Bind("MaDBH,NgayDat,NgayGiao,DCGH,MaXP,MaNV,MaKH")] DonBH donbh)
    {
        // Kiểm tra lại lúc lưu: khách có thể hủy trong khi nhân viên đang mở trang Sửa
        if (_context.DonBH_CT(donbh.MaDBH)?.DaHuy == true)
        {
            TempData["Loi"] = "Đơn hàng này khách đã hủy nên không thể sửa.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            ApDungNhanVienLap(donbh, false);
            _context.DonBH_Sua(donbh);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Không sửa được: " + (ex.InnerException?.Message ?? ex.Message));
            NapDanhSachChon();
            return View(donbh);
        }
    }

    // POST: DONBHS/CapNhatTrangThai
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CapNhatTrangThai(string MaDBH)
    {
        var donbh = _context.DonBH_CT(MaDBH);
        if (donbh == null) return NotFound();

        if (donbh.DaHuy)
        {
            TempData["Loi"] = "Đơn hàng này khách đã hủy nên không thể xử lý.";
            return RedirectToAction(nameof(Index));
        }

        if (donbh.NgayGiao.HasValue)
        {
            TempData["Loi"] = "Đơn hàng này đã được xử lý trước đó.";
            return RedirectToAction(nameof(Index));
        }

        // 0 dòng = khách vừa hủy (hoặc người khác vừa xử lý) đúng lúc nhân viên bấm nút
        if (_context.DonBH_DanhDauDaXuLy(MaDBH) == 0)
        {
            TempData["Loi"] = "Không cập nhật được: đơn vừa được khách hủy hoặc đã được xử lý trước đó.";
            return RedirectToAction(nameof(Index));
        }
        TempData["Thanh"] = "Đã cập nhật trạng thái đơn hàng thành công.";
        return RedirectToAction(nameof(Index));
    }

    // POST: DONBHS/CapNhatDaGiao  (đơn đang vận chuyển -> đã giao)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CapNhatDaGiao(string MaDBH)
    {
        var donbh = _context.DonBH_CT(MaDBH);
        if (donbh == null) return NotFound();

        if (donbh.DaHuy)
        {
            TempData["Loi"] = "Đơn hàng này khách đã hủy nên không thể đánh dấu đã giao.";
            return RedirectToAction(nameof(Index));
        }

        if (donbh.GiaiDoan != 1)
        {
            TempData["Loi"] = "Chỉ đơn đang vận chuyển mới đánh dấu được là đã giao.";
            return RedirectToAction(nameof(Index));
        }

        _context.DonBH_DanhDauDaGiao(MaDBH);
        TempData["Thanh"] = "Đã đánh dấu đơn hàng là đã giao.";
        return RedirectToAction(nameof(Index));
    }

    // GET: DONBHS/Delete
    [SessionAuthorize(QuanTri = true)]
    public IActionResult Delete(string MaDBH)
    {
        var donbh = _context.DonBH_CT(MaDBH);
        if (donbh == null) return NotFound();
        return View(donbh);
    }

    // POST: DONBHS/Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [SessionAuthorize(QuanTri = true)]
    public IActionResult DeleteConfirmed(string MaDBH)
    {
        try
        {
            _context.DonBH_Xoa(MaDBH); TempData["Thanh"] = WebQLBH.Services.LoiXoa.DaXoa("DonBH");
        }
        catch (Exception ex)
        {
            // Thuong gap khi don hang da co chi tiet (bang CTBH tham chieu den)
            TempData["Loi"] = WebQLBH.Services.LoiXoa.ThongBao(ex);
        }
        return RedirectToAction(nameof(Index));
    }
}
