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
    public class DepartmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DepartmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Department
        [AccessAuthorize("d44e782d-1149-43a9-a78d-69e1c1df7c41")]
        public async Task<IActionResult> Index()
        {
            return View(await _context.Departments
                .Where(c => c.IsActive)
                .OrderByDescending(c => c.CreatedDate)
                .ToListAsync());
        }

        // GET: Department/Details/5
        [AccessAuthorize("901235b9-3a21-4b51-9b23-3210984120aa")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var DepartmentMaster = await _context.Departments
                .FirstOrDefaultAsync(m => m.Id == id);
            if (DepartmentMaster == null)
            {
                return NotFound();
            }

            return View(DepartmentMaster);
        }

        // GET: Department/Create
        [AccessAuthorize("909835b9-3a21-45c1-9b23-3210984120aa")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Department/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AccessAuthorize("909835b9-3a21-45c1-9b23-3210984120aa")]
        public async Task<IActionResult> Create([Bind("DepartmentName,Description,Id")] DepartmentMaster DepartmentMaster)
        {
            if (ModelState.IsValid)
            {
                var exists = await _context.Departments.AnyAsync(x => x.DepartmentName == DepartmentMaster.DepartmentName);
                if (exists)
                {
                    ModelState.AddModelError("DepartmentName", "This Department Name already exists.");
                    return View(DepartmentMaster);
                }
                _context.Add(DepartmentMaster);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(DepartmentMaster);
        }

        // GET: Department/Edit/5
        [AccessAuthorize("901235b9-9821-4d10-4b51-3219184120aa")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var DepartmentMaster = await _context.Departments.FindAsync(id);
            if (DepartmentMaster == null)
            {
                return NotFound();
            }
            return View(DepartmentMaster);
        }

        // POST: Department/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AccessAuthorize("901235b9-9821-4d10-4b51-3219184120aa")]
        public async Task<IActionResult> Edit(int id, [Bind("DepartmentName,Description,Id")] DepartmentMaster DepartmentMaster)
        {
            if (id != DepartmentMaster.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var exists = await _context.Departments.AnyAsync(x => x.DepartmentName == DepartmentMaster.DepartmentName && x.Id != id);
                if (exists)
                {
                    ModelState.AddModelError("DepartmentName", "This Department Name already exists.");
                    return View(DepartmentMaster);
                }

                var existingDepartment = await _context.Departments.FindAsync(id);
                if (existingDepartment == null) return NotFound();

                existingDepartment.DepartmentName = DepartmentMaster.DepartmentName;
                existingDepartment.Description = DepartmentMaster.Description;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(DepartmentMaster);
        }

        // GET: Department/Delete/5
        [AccessAuthorize("901235b9-3a21-9c12-89a1-52366012hy23")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var DepartmentMaster = await _context.Departments
                .FirstOrDefaultAsync(m => m.Id == id && m.Id != 1);
            if (DepartmentMaster == null)
            {
                return NotFound();
            }

            return View(DepartmentMaster);
        }

        // POST: Department/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [AccessAuthorize("901235b9-3a21-9c12-89a1-52366012hy23")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var DepartmentMaster = await _context.Departments.FindAsync(id);
            if (DepartmentMaster != null)
            {
                _context.Departments.Remove(DepartmentMaster);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DepartmentMasterExists(int id)
        {
            return _context.Departments.Any(e => e.Id == id);
        }
    }
}
