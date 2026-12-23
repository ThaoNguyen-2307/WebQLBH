using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebQLBH.Data;
using WebQLBH.Models;

namespace WebQLBH.Controllers
{
    [SessionAuthorize]
    public class DonViTinhsController : Controller
    {
        private readonly AppDbContext _context;

        public DonViTinhsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: DonViTinhs
        public async Task<IActionResult> Index()
        {
            return View(await _context.DonViTinhs.ToListAsync());
        }

        // GET: DonViTinhs/Details/5
        public async Task<IActionResult> Details(byte? madvt)
        {
            if (madvt == null)
            {
                return NotFound();
            }

            var dvt = _context.DonViTinh_CT(madvt).FirstOrDefault();

            if (dvt == null)
            {
                return NotFound();
            }

            return View(dvt);
        }

        // GET: DonViTinhs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: DonViTinhs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TenDVT")] DonViTinh dvt)
        {
            if (ModelState.IsValid)
            {
                _context.DonViTinh_Them(dvt);
                return RedirectToAction(nameof(Index));
            }
            return View(dvt);
        }

        // GET: DonViTinhs/Edit/5
        public async Task<IActionResult> Edit(byte? madvt)
        {
            if (madvt == null)
            {
                return NotFound();
            }

            var dvt = await _context.DonViTinhs.FindAsync(madvt);
            if (dvt == null)
            {
                return NotFound();
            }
            return View(dvt);
        }

        // POST: DonViTinhs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(byte? madvt, [Bind("MaDVT,TenDVT")] DonViTinh dvt)
        {
            if (madvt != dvt.MaDVT)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.DonViTinh_Sua(dvt);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DonViTinhExists(dvt.MaDVT))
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
            return View(dvt);
        }

        // GET: DonViTinhs/Delete/5
        [SessionAuthorize(QuanTri = true)]
        public async Task<IActionResult> Delete(byte? madvt)
        {
            if (madvt == null)
            {
                return NotFound();
            }

            var dvt = await _context.DonViTinhs
                .FirstOrDefaultAsync(m => m.MaDVT == madvt);
            if (dvt == null)
            {
                return NotFound();
            }

            return View(dvt);
        }

        // POST: DonViTinhs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [SessionAuthorize(QuanTri = true)]
        public async Task<IActionResult> DeleteConfirmed(byte? madvt)
        {
            if (madvt != null)
            {
                try { _context.DonViTinh_Xoa(madvt); TempData["Thanh"] = WebQLBH.Services.LoiXoa.DaXoa("DonViTinh"); }
                catch (Exception ex) { TempData["Loi"] = WebQLBH.Services.LoiXoa.ThongBao(ex); }
            }
            return RedirectToAction(nameof(Index));
        }

        private bool DonViTinhExists(byte? madvt)
        {
            return _context.DonViTinhs.Any(e => e.MaDVT == madvt);
        }
    }
}