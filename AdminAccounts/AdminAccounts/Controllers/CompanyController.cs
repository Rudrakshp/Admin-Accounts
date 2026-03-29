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
    public class CompanyController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public CompanyController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Company
        [AccessAuthorize("4644b864-de13-4238-b22f-abff031736be")]
        public async Task<IActionResult> Index()
        {
            var departmentId = GetRequiredDepartmentId();
            return View(await _context.Companies
                .Where(c => c.IsActive && c.DepartmentId == departmentId)
                .OrderByDescending(c => c.CreatedDate)
                .ToListAsync());
        }

        // GET: Company/Details/5
        [AccessAuthorize("94f923b3-821b-4659-994c-8fa29819662b")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departmentId = GetRequiredDepartmentId();
            var companyMaster = await _context.Companies
                .FirstOrDefaultAsync(m => m.Id == id && m.DepartmentId == departmentId);
            if (companyMaster == null)
            {
                return NotFound();
            }

            return View(companyMaster);
        }

        // GET: Company/Create
        [AccessAuthorize("06bf3663-1047-473d-b58a-1497ee4f8249")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Company/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AccessAuthorize("06bf3663-1047-473d-b58a-1497ee4f8249")]
        public async Task<IActionResult> Create([Bind("CompanyName,Description,Id")] CompanyMaster companyMaster)
        {
            if (ModelState.IsValid)
            {
                var departmentId = GetRequiredDepartmentId();
                var exists = await _context.Companies.AnyAsync(x => x.CompanyName == companyMaster.CompanyName && x.DepartmentId == departmentId);
                if (exists)
                {
                    ModelState.AddModelError("CompanyName", "This Company Name already exists.");
                    return View(companyMaster);
                }
                companyMaster.DepartmentId = departmentId;
                _context.Add(companyMaster);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(companyMaster);
        }

        // GET: Company/Edit/5
        [AccessAuthorize("b4b76e19-f85e-435f-8562-398ae02b6275")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departmentId = GetRequiredDepartmentId();
            var companyMaster = await _context.Companies.FirstOrDefaultAsync(c => c.Id == id && c.DepartmentId == departmentId);
            if (companyMaster == null)
            {
                return NotFound();
            }
            return View(companyMaster);
        }

        // POST: Company/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AccessAuthorize("b4b76e19-f85e-435f-8562-398ae02b6275")]
        public async Task<IActionResult> Edit(int id, [Bind("CompanyName,Description,Id")] CompanyMaster companyMaster)
        {
            if (id != companyMaster.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var departmentId = GetRequiredDepartmentId();
                var exists = await _context.Companies.AnyAsync(x => x.CompanyName == companyMaster.CompanyName && x.Id != id && x.DepartmentId == departmentId);
                if (exists)
                {
                    ModelState.AddModelError("CompanyName", "This Company Name already exists.");
                    return View(companyMaster);
                }

                var existingCompany = await _context.Companies.FirstOrDefaultAsync(c => c.Id == id && c.DepartmentId == departmentId);
                if (existingCompany == null) return NotFound();

                existingCompany.CompanyName = companyMaster.CompanyName;
                existingCompany.Description = companyMaster.Description;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(companyMaster);
        }

        // GET: Company/Delete/5
        [AccessAuthorize("481a93b0-a093-4850-9d2c-6da920a4d8ac")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departmentId = GetRequiredDepartmentId();
            var companyMaster = await _context.Companies
                .FirstOrDefaultAsync(m => m.Id == id && m.DepartmentId == departmentId);
            if (companyMaster == null)
            {
                return NotFound();
            }

            return View(companyMaster);
        }

        // POST: Company/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [AccessAuthorize("481a93b0-a093-4850-9d2c-6da920a4d8ac")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var departmentId = GetRequiredDepartmentId();
            var companyMaster = await _context.Companies.FirstOrDefaultAsync(c => c.Id == id && c.DepartmentId == departmentId);
            if (companyMaster != null)
            {
                _context.Companies.Remove(companyMaster);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CompanyMasterExists(int id)
        {
            var departmentId = GetRequiredDepartmentId();
            return _context.Companies.Any(e => e.Id == id && e.DepartmentId == departmentId);
        }
    }
}
