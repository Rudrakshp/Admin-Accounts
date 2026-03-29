using AdminAccounts.Attribute;
using AdminAccounts.Data;
using AdminAccounts.Helpers;
using AdminAccounts.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdminAccounts.Controllers
{
    [SessionAuthorize]
    public class PriceTypeController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public PriceTypeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: PriceType
        [AccessAuthorize("9c0d1e2f-3a4b-5c6d-7e8f-765849301a87")]
        public async Task<IActionResult> Index()
        {
            var departmentId = GetRequiredDepartmentId();
            return View(await _context.PriceType
                .Where(c => c.IsActive && c.DepartmentId == departmentId)
                .OrderByDescending(p => p.CreatedDate)
                .ToListAsync());
        }

        // GET: PriceType/Details/5
        [AccessAuthorize("3c4d5e6f-7a8b-9c0d-1e2f-109283745e21")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departmentId = GetRequiredDepartmentId();
            var priceTypeMaster = await _context.PriceType
                .FirstOrDefaultAsync(m => m.Id == id && m.DepartmentId == departmentId);
            if (priceTypeMaster == null)
            {
                return NotFound();
            }

            return View(priceTypeMaster);
        }

        // GET: PriceType/Create
        [AccessAuthorize("5c6d7e8f-9a0b-1c2d-3e4f-876950412b98")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: PriceType/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AccessAuthorize("5c6d7e8f-9a0b-1c2d-3e4f-876950412b98")]
        public async Task<IActionResult> Create([Bind("PriceType,Id")] PriceTypeMaster priceTypeMaster)
        {
            if (ModelState.IsValid)
            {
                var departmentId = GetRequiredDepartmentId();
                var exists = await _context.PriceType.AnyAsync(x => x.PriceType == priceTypeMaster.PriceType.ToUpper() && x.DepartmentId == departmentId);
                if (exists)
                {
                    // Show error on specific field
                    ModelState.AddModelError("PriceType", "This price type already exists.");
                    return View(priceTypeMaster);
                }
                priceTypeMaster.PriceType = priceTypeMaster.PriceType.ToUpper();
                priceTypeMaster.DepartmentId = departmentId;
                _context.Add(priceTypeMaster);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(priceTypeMaster);
        }

        // GET: PriceType/Edit/5
        [AccessAuthorize("1c2d3e4f-5a6b-7c8d-9e0f-987061523c09")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departmentId = GetRequiredDepartmentId();
            var priceTypeMaster = await _context.PriceType.FirstOrDefaultAsync(m => m.Id == id && m.DepartmentId == departmentId);
            if (priceTypeMaster == null)
            {
                return NotFound();
            }
            return View(priceTypeMaster);
        }

        // POST: PriceType/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AccessAuthorize("1c2d3e4f-5a6b-7c8d-9e0f-987061523c09")]
        public async Task<IActionResult> Edit(int id, [Bind("PriceType,Id")] PriceTypeMaster priceTypeMaster)
        {
            if (id != priceTypeMaster.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var departmentId = GetRequiredDepartmentId();
                var exists = await _context.PriceType.AnyAsync(x => x.PriceType == priceTypeMaster.PriceType.ToUpper() && x.Id != id && x.DepartmentId == departmentId);
                if (exists)
                {
                    ModelState.AddModelError("PriceType", "This price type already exists.");
                    return View(priceTypeMaster);
                }

                var existingPriceType = await _context.PriceType.FirstOrDefaultAsync(m => m.Id == id && m.DepartmentId == departmentId);
                if (existingPriceType == null) return NotFound();

                existingPriceType.PriceType = priceTypeMaster.PriceType.ToUpper();

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(priceTypeMaster);
        }

        // GET: PriceType/Delete/5
        [AccessAuthorize("7c8d9e0f-1a2b-3c4d-5e6f-098172634d10")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departmentId = GetRequiredDepartmentId();
            var priceTypeMaster = await _context.PriceType
                .FirstOrDefaultAsync(m => m.Id == id && m.DepartmentId == departmentId);
            if (priceTypeMaster == null)
            {
                return NotFound();
            }

            return View(priceTypeMaster);
        }

        // POST: PriceType/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [AccessAuthorize("7c8d9e0f-1a2b-3c4d-5e6f-098172634d10")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var departmentId = GetRequiredDepartmentId();
            var priceTypeMaster = await _context.PriceType.FirstOrDefaultAsync(m => m.Id == id && m.DepartmentId == departmentId);
            if (priceTypeMaster != null)
            {
                _context.PriceType.Remove(priceTypeMaster);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PriceTypeMasterExists(int id)
        {
            var departmentId = GetRequiredDepartmentId();
            return _context.PriceType.Any(e => e.Id == id && e.DepartmentId == departmentId);
        }
    }
}
