using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebQLBH.Data;
using WebQLBH.Models;

namespace WebQLBH.Controllers
{
    [SessionAuthorize]
    public class SPsController : Controller
    {
        private readonly AppDbContext _context;

        public SPsController(AppDbContext context)
        {
            _context = context;
        }

        // 1. Hiển thị danh sách sản phẩm
        public async Task<IActionResult> Index()
        {
            var list = _context.SP_DS();
            return View(list);
        }

        // GET: SPs/Create
        [HttpGet]
        public IActionResult Create()
        {
            // Lấy danh sách Loại sản phẩm để hiển thị tên lên Dropdown trên giao diện
            ViewData["MaLSP"] = new SelectList(_context.LoaiSP_DS(), "MaLSP", "TenLSP");

            // Lấy danh sách Đơn vị tính để hiển thị tên lên Dropdown trên giao diện
            ViewData["MaDVT"] = new SelectList(_context.DonViTinh_DS(), "MaDVT", "TenDVT");

            return View();
        }

        // 3. Xử lý thêm mới (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SP sanPham)
        {
            // Kiểm tra và gán ViewData cho dropdown nếu ModelState không hợp lệ
            ViewData["MaLSP"] = new SelectList(_context.LoaiSP_DS(), "MaLSP", "TenLSP", sanPham.MaLSP);
            ViewData["MaDVT"] = new SelectList(_context.DonViTinh_DS(), "MaDVT", "TenDVT", sanPham.MaDVT);

            if (ModelState.IsValid)
            {
                try
                {
                    // Gọi hàm thực thi Stored Procedure đã viết sẵn trong AppDbContext
                    _context.SP_Them(sanPham);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi khi thêm mới sản phẩm: " + ex.Message);
                }
            }
            return View(sanPham);
        }

        // 4. Giao diện sửa (GET)
        public async Task<IActionResult> Edit(string? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sanPham = _context.SP_CT(id);
            if (sanPham == null)
            {
                return NotFound();
            }

            // Gán dữ liệu cho Dropdown Loại sản phẩm và Đơn vị tính
            ViewData["MaLSP"] = new SelectList(_context.LoaiSP_DS(), "MaLSP", "TenLSP", sanPham.MaLSP);
            ViewData["MaDVT"] = new SelectList(_context.DonViTinh_DS(), "MaDVT", "TenDVT", sanPham.MaDVT);

            return View(sanPham);
        }

        // 5. Xử lý sửa (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, SP sanPham)
        {
            if (id != sanPham.MaSP)
            {
                return NotFound();
            }

            // Gán lại ViewData phòng khi ModelState không hợp lệ phải trả về View
            ViewData["MaLSP"] = new SelectList(_context.LoaiSP_DS(), "MaLSP", "TenLSP", sanPham.MaLSP);
            ViewData["MaDVT"] = new SelectList(_context.DonViTinh_DS(), "MaDVT", "TenDVT", sanPham.MaDVT);

            if (ModelState.IsValid)
            {
                try
                {
                    // Gọi Stored Procedure Sửa đã viết trong AppDbContext
                    _context.SP_Sua(sanPham);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi khi cập nhật sản phẩm: " + ex.Message);
                }
            }
            return View(sanPham);
        }

        // 6. Giao diện xóa (GET)
        [SessionAuthorize(QuanTri = true)]
        public async Task<IActionResult> Delete(string? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var sanPham = await _context.SP.FindAsync(id);
            if (sanPham == null)
            {
                return NotFound();
            }
            return View(sanPham);
        }

        // 7. Xử lý xóa (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [SessionAuthorize(QuanTri = true)]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var sanPham = await _context.SP.FindAsync(id);
            if (sanPham != null)
            {
                try
                {
                    _context.SP.Remove(sanPham);
                    await _context.SaveChangesAsync(); TempData["Thanh"] = WebQLBH.Services.LoiXoa.DaXoa("SP");
                }
                catch (Exception ex) { TempData["Loi"] = WebQLBH.Services.LoiXoa.ThongBao(ex); }
            }
            return RedirectToAction(nameof(Index));
        }

        // 8. Giao diện chi tiết (GET)
        public async Task<IActionResult> Details(string? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sanPham = _context.SP_CT(id);
            if (sanPham == null)
            {
                return NotFound();
            }
            return View(sanPham);
        }
    }
}