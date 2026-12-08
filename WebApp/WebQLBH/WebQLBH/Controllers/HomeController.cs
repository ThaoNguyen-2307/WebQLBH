using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebQLBH.Data;
using WebQLBH.Models;

namespace WebQLBH.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        private const int CoTrang = 12;
        public HomeController(AppDbContext context) { _context = context; }

        // Trang chủ (landing)
        public IActionResult Index()
        {
            return View(new HomeViewModel { DanhMuc = _context.LoaiSP_DS(), TatCa = _context.SP_DS() });
        }

        // Cửa hàng: tìm kiếm + lọc nhóm/loại/giá + sắp xếp + phân trang
        public IActionResult CuaHang(string? q, byte? nhom, short? loai, string? gia, string? sapxep, int trang = 1)
        {
            var dm = _context.LoaiSP_DS();
            var ds = _context.SP_DS();

            if (!string.IsNullOrWhiteSpace(q))
                ds = ds.Where(s => (s.TenSanPham ?? "").Contains(q.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
            if (loai.HasValue) ds = ds.Where(s => s.MaLSP == loai.Value).ToList();
            else if (nhom.HasValue)
            {
                var ids = dm.Where(l => l.MaNSP == nhom.Value).Select(l => l.MaLSP).ToHashSet();
                ds = ds.Where(s => ids.Contains(s.MaLSP)).ToList();
            }
            ds = gia switch
            {
                "duoi500" => ds.Where(s => s.DonGia < 500000).ToList(),
                "500-2tr" => ds.Where(s => s.DonGia >= 500000 && s.DonGia < 2000000).ToList(),
                "2-10tr" => ds.Where(s => s.DonGia >= 2000000 && s.DonGia < 10000000).ToList(),
                "tren10tr" => ds.Where(s => s.DonGia >= 10000000).ToList(),
                _ => ds
            };
            ds = sapxep switch
            {
                "giatang" => ds.OrderBy(s => s.DonGia).ToList(),
                "giagiam" => ds.OrderByDescending(s => s.DonGia).ToList(),
                "ten" => ds.OrderBy(s => s.TenSanPham).ToList(),
                _ => ds
            };

            int tong = ds.Count, tongTrang = Math.Max(1, (int)Math.Ceiling(tong / (double)CoTrang));
            trang = Math.Clamp(trang, 1, tongTrang);
            return View(new HomeViewModel
            {
                DanhMuc = dm, SanPham = ds.Skip((trang - 1) * CoTrang).Take(CoTrang).ToList(),
                TuKhoa = q, MaNSP = nhom, MaLSP = loai, Gia = gia, SapXep = sapxep,
                Trang = trang, TongTrang = tongTrang, Tong = tong
            });
        }

        public IActionResult ChiTiet(string? id)
        {
            if (string.IsNullOrWhiteSpace(id)) return NotFound();
            var sp = _context.SP_CT(id);
            if (sp == null) return NotFound();
            ViewBag.LienQuan = _context.SP_DS()
                .Where(s => s.MaLSP == sp.MaLSP && s.MaSP?.Trim() != sp.MaSP?.Trim()).Take(4).ToList();
            return View(sp);
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() =>
            View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
