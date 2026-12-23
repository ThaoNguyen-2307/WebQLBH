using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebQLBH.Data;
using WebQLBH.Models;

namespace WebQLBH.Controllers
{
    [SessionAuthorize]
    public class NhomSPsController : Controller
    {
        private readonly AppDbContext _context;

        public NhomSPsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: NhomSPs (Hiển thị danh sách dùng Stored Procedure NhomSP_DS)
        public async Task<IActionResult> Index()
        {
            // Gọi thủ tục lấy danh sách NhomSP
            var data = await _context.NhomSPs.FromSqlRaw("EXEC NhomSP_DS").ToListAsync();
            return View(data);
        }

        // GET: NhomSPs/Details/5 (Hiển thị chi tiết)
        public async Task<IActionResult> Details(byte? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nhomSP = _context.NhomSPs
                .FromSqlRaw("EXEC NhomSP_CT @MaNSP = {0}", id)
                .AsEnumerable()
                .FirstOrDefault();

            if (nhomSP == null)
            {
                return NotFound();
            }

            return View(nhomSP);
        }

        // GET: NhomSPs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: NhomSPs/Create (Thêm mới dùng Stored Procedure NhomSP_Them)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("MaNSP,TenNSP")] NhomSP nhomSP)
        {
            if (ModelState.IsValid)
            {
                // Gọi hàm thêm mới đã viết trong AppDbContext
                _context.NhomSP_Them(nhomSP);
                return RedirectToAction(nameof(Index));
            }
            return View(nhomSP);
        }

        // GET: NhomSPs/Edit/5
        public async Task<IActionResult> Edit(byte? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nhomSP = _context.NhomSPs
                .FromSqlRaw("EXEC NhomSP_CT @MaNSP = {0}", id)
                .AsEnumerable()
                .FirstOrDefault();

            if (nhomSP == null)
            {
                return NotFound();
            }
            return View(nhomSP);
        }

        // POST: NhomSPs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(byte id, [Bind("MaNSP,TenNSP")] NhomSP nhomSP)
        {
            if (id != nhomSP.MaNSP)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.NhomSP_Sua(nhomSP);
                }
                catch (DbUpdateConcurrencyException)
                {
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(nhomSP);
        }

        // GET: NhomSPs/Delete/5
        [SessionAuthorize(QuanTri = true)]
        public async Task<IActionResult> Delete(byte? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Dùng .AsEnumerable() kết hợp .FirstOrDefault() để gọi SP chi tiết an toàn
            var nhomSP = _context.NhomSPs
                .FromSqlRaw("EXEC NhomSP_CT @MaNSP = {0}", id)
                .AsEnumerable()
                .FirstOrDefault();

            if (nhomSP == null)
            {
                return NotFound();
            }

            return View(nhomSP);
        }

        // POST: NhomSPs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [SessionAuthorize(QuanTri = true)]
        public IActionResult DeleteConfirmed(byte id)
        {
            try { _context.NhomSP_Xoa(id); TempData["Thanh"] = WebQLBH.Services.LoiXoa.DaXoa("NhomSP"); }
            catch (Exception ex) { TempData["Loi"] = WebQLBH.Services.LoiXoa.ThongBao(ex); }
            return RedirectToAction(nameof(Index));
        }
    }
}