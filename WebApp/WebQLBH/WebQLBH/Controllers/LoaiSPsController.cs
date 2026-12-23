using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebQLBH.Data;
using WebQLBH.Models;

namespace WebQLBH.Controllers
{
    [SessionAuthorize]
    public class LoaiSPsController : Controller
    {
        private readonly AppDbContext _context;

        public LoaiSPsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: LoaiSPs/Create
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.NhomSPs = new SelectList(_context.NhomSP_DS(), "MaNSP", "TenNSP");
            return View();
        }

        // POST: LoaiSPs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("MaLSP,TenLSP,MaNSP")] LoaiSP loaisp)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.LoaiSP_Them(loaisp);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi khi thêm mới: " + ex.Message);
                }
            }

            ViewBag.NhomSPs = new SelectList(_context.NhomSP_DS(), "MaNSP", "TenNSP", loaisp.MaNSP);
            return View(loaisp);
        }

        // GET: LoaiSPs
        public IActionResult Index()
        {
            var data = _context.LoaiSP_DS();
            return View(data);
        }

        // GET: LoaiSPs/Details/5
        public IActionResult Details(short? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var loaisp = _context.LoaiSP_CT(id.Value);
            if (loaisp == null)
            {
                return NotFound();
            }

            return View(loaisp);
        }

        // GET: LoaiSPs/Edit/5
        public IActionResult Edit(short? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var loaisp = _context.LoaiSP_CT(id.Value);
            if (loaisp == null)
            {
                return NotFound();
            }

            ViewBag.NhomSPs = new SelectList(_context.NhomSP_DS(), "MaNSP", "TenNSP", loaisp.MaNSP);
            return View(loaisp);
        }

        // POST: LoaiSPs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(short? id, [Bind("MaLSP,TenLSP,MaNSP")] LoaiSP loaisp)
        {
            if (id != loaisp.MaLSP)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.LoaiSP_Sua(loaisp);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (_context.LoaiSP_CT(loaisp.MaLSP) == null)
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            ViewBag.NhomSPs = new SelectList(_context.NhomSP_DS(), "MaNSP", "TenNSP", loaisp.MaNSP);
            return View(loaisp);
        }

        // GET: LoaiSPs/Delete/5
        [SessionAuthorize(QuanTri = true)]
        public IActionResult Delete(short? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var loaisp = _context.LoaiSP_CT(id.Value);
            if (loaisp == null)
            {
                return NotFound();
            }

            return View(loaisp);
        }

        // POST: LoaiSPs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [SessionAuthorize(QuanTri = true)]
        public IActionResult DeleteConfirmed(short? id)
        {
            if (id != null)
            {
                try { _context.LoaiSP_Xoa(id.Value); TempData["Thanh"] = WebQLBH.Services.LoiXoa.DaXoa("LoaiSP"); }
                catch (Exception ex) { TempData["Loi"] = WebQLBH.Services.LoiXoa.ThongBao(ex); }
            }

            return RedirectToAction(nameof(Index));
        }

        private bool LoaiSPExists(short? malsp)
        {
            return _context.LoaiSPs.Any(e => e.MaLSP == malsp);
        }
    }
}