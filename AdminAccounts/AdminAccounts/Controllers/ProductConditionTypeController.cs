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
    public class ProductConditionTypeController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public ProductConditionTypeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: ProductConditionType
        [AccessAuthorize("e1c9023b-5f67-8b92-0c34-21039485cb32")]
        public async Task<IActionResult> Index()
        {
            var departmentId = GetRequiredDepartmentId();
            return View(await _context.ProductConditionTypes
                .Where(c => c.IsActive && c.DepartmentId == departmentId)
                .OrderByDescending(p => p.CreatedDate)
                .ToListAsync());
        }

        // GET: ProductConditionType/Details/5
        [AccessAuthorize("1a2b3c4d-5e6f-7a8b-9c0d-654738290f76")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departmentId = GetRequiredDepartmentId();
            var productConditionType = await _context.ProductConditionTypes
                .FirstOrDefaultAsync(m => m.Id == id && m.DepartmentId == departmentId);
            if (productConditionType == null)
            {
                return NotFound();
            }

            return View(productConditionType);
        }

        // GET: ProductConditionType/Create
        [AccessAuthorize("1f789ab2-6c78-9d03-1d45-32140596dc43")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: ProductConditionType/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AccessAuthorize("1f789ab2-6c78-9d03-1d45-32140596dc43")]
        public async Task<IActionResult> Create([Bind("Name,Description,Id")] ProductConditionType productConditionType)
        {
            if (ModelState.IsValid)
            {
                var departmentId = GetRequiredDepartmentId();
                var exists = await _context.ProductConditionTypes.AnyAsync(x => x.Name == productConditionType.Name && x.DepartmentId == departmentId);
                if (exists)
                {
                    ModelState.AddModelError("Name", "This Name already exists.");
                    return View(productConditionType);
                }
                productConditionType.DepartmentId = departmentId;
                _context.Add(productConditionType);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(productConditionType);
        }

        // GET: ProductConditionType/Edit/5
        [AccessAuthorize("9a2b3c4d-7e89-0f14-2e56-43251607ed54")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departmentId = GetRequiredDepartmentId();
            var productConditionType = await _context.ProductConditionTypes.FirstOrDefaultAsync(m => m.Id == id && m.DepartmentId == departmentId);
            if (productConditionType == null)
            {
                return NotFound();
            }
            return View(productConditionType);
        }

        // POST: ProductConditionType/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AccessAuthorize("9a2b3c4d-7e89-0f14-2e56-43251607ed54")]
        public async Task<IActionResult> Edit(int id, [Bind("Name,Description,Id")] ProductConditionType productConditionType)
        {
            if (id != productConditionType.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var departmentId = GetRequiredDepartmentId();
                var exists = await _context.ProductConditionTypes.AnyAsync(x => x.Name == productConditionType.Name && x.Id != id && x.DepartmentId == departmentId);
                if (exists)
                {
                    ModelState.AddModelError("Name", "This Name already exists.");
                    return View(productConditionType);
                }

                var existingProductConditionType = await _context.ProductConditionTypes.FirstOrDefaultAsync(m => m.Id == id && m.DepartmentId == departmentId);
                if (existingProductConditionType == null) return NotFound();

                existingProductConditionType.Name = productConditionType.Name;
                existingProductConditionType.Description = productConditionType.Description;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(productConditionType);
        }

        // GET: ProductConditionType/Delete/5
        [AccessAuthorize("5e6f7a8b-8c90-1a25-3f67-54362718fe65")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departmentId = GetRequiredDepartmentId();
            var productConditionType = await _context.ProductConditionTypes
                .FirstOrDefaultAsync(m => m.Id == id && m.DepartmentId == departmentId);
            if (productConditionType == null)
            {
                return NotFound();
            }

            return View(productConditionType);
        }

        // POST: ProductConditionType/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [AccessAuthorize("5e6f7a8b-8c90-1a25-3f67-54362718fe65")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var departmentId = GetRequiredDepartmentId();
            var productConditionType = await _context.ProductConditionTypes.FirstOrDefaultAsync(m => m.Id == id && m.DepartmentId == departmentId);
            if (productConditionType != null)
            {
                _context.ProductConditionTypes.Remove(productConditionType);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProductConditionTypeExists(int id)
        {
            var departmentId = GetRequiredDepartmentId();
            return _context.ProductConditionTypes.Any(e => e.Id == id && e.DepartmentId == departmentId);
        }
    }
}
