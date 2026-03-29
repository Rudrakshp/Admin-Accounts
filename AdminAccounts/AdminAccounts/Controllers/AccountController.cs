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
    public class AccountController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Account
        [AccessAuthorize("9c0d1e2f-3a4b-5c6d-7e8f-76584930b487")]
        public async Task<IActionResult> Index()
        {
            var departmentId = GetRequiredDepartmentId();
            return View(await _context.Accounts
                .Where(c => c.IsActive && c.DepartmentId == departmentId)
                .Include(a => a.PriceType)
                .OrderByDescending(a => a.CreatedDate)
                .ToListAsync());
        }

        // GET: Account/Details/5
        [AccessAuthorize("3c4d5e6f-7a8b-9c0d-1e2f-10928374f821")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departmentId = GetRequiredDepartmentId();
            var accountMaster = await _context.Accounts.Include(a => a.PriceType).FirstOrDefaultAsync(m => m.Id == id && m.DepartmentId == departmentId);
            if (accountMaster == null)
            {
                return NotFound();
            }

            return View(accountMaster);
        }

        // GET: Account/Create
        [AccessAuthorize("5c6d7e8f-9a0b-1c2d-3e4f-87695041c598")]
        public IActionResult Create()
        {
            LoadDropdowns();
            return View();
        }

        // POST: Account/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AccessAuthorize("5c6d7e8f-9a0b-1c2d-3e4f-87695041c598")]
        public async Task<IActionResult> Create([Bind("AccountName,Description,OpeningBalance,PriceTypeId,Id")] AccountMaster accountMaster)
        {
            if (ModelState.IsValid)
            {
                var departmentId = GetRequiredDepartmentId();
                var exists = await _context.Accounts.AnyAsync(x => x.AccountName == accountMaster.AccountName && x.DepartmentId == departmentId);
                if (exists)
                {
                    LoadDropdowns();
                    ModelState.AddModelError("AccountName", "This Account Name already exists.");
                    return View(accountMaster);
                }
                accountMaster.DepartmentId = departmentId;
                accountMaster.CurrentBalance = accountMaster.OpeningBalance;
                _context.Add(accountMaster);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            LoadDropdowns();
            return View(accountMaster);
        }

        // GET: Account/Edit/5
        [AccessAuthorize("1c2d3e4f-5a6b-7c8d-9e0f-98706152d609")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departmentId = GetRequiredDepartmentId();
            var accountMaster = await _context.Accounts.FirstOrDefaultAsync(a => a.Id == id && a.DepartmentId == departmentId);
            if (accountMaster == null)
            {
                return NotFound();
            }
            LoadDropdowns();
            return View(accountMaster);
        }

        // POST: Account/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AccessAuthorize("1c2d3e4f-5a6b-7c8d-9e0f-98706152d609")]
        public async Task<IActionResult> Edit(int id, [Bind("AccountName,Description,PriceTypeId,Id")] AccountMaster accountMaster)
        {
            if (id != accountMaster.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var departmentId = GetRequiredDepartmentId();
                var exists = await _context.Accounts.AnyAsync(x => x.AccountName == accountMaster.AccountName && x.Id != id && x.DepartmentId == departmentId);
                if (exists)
                {
                    LoadDropdowns();
                    ModelState.AddModelError("AccountName", "This Account Name already exists.");
                    return View(accountMaster);
                }
                var existingAccount = await _context.Accounts.FirstOrDefaultAsync(a => a.Id == id && a.DepartmentId == departmentId);
                if (existingAccount == null) return NotFound();

                existingAccount.AccountName = accountMaster.AccountName;
                existingAccount.Description = accountMaster.Description;
                existingAccount.PriceTypeId = accountMaster.PriceTypeId;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            LoadDropdowns();
            return View(accountMaster);
        }

        // GET: Account/Delete/5
        [AccessAuthorize("7c8d9e0f-1a2b-3c4d-5e6f-09817263e710")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departmentId = GetRequiredDepartmentId();
            var accountMaster = await _context.Accounts.Include(a => a.PriceType).FirstOrDefaultAsync(m => m.Id == id && m.DepartmentId == departmentId);
            if (accountMaster == null)
            {
                return NotFound();
            }

            return View(accountMaster);
        }

        // POST: Account/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [AccessAuthorize("7c8d9e0f-1a2b-3c4d-5e6f-09817263e710")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var departmentId = GetRequiredDepartmentId();
            var accountMaster = await _context.Accounts.FirstOrDefaultAsync(a => a.Id == id && a.DepartmentId == departmentId);
            if (accountMaster != null)
            {
                _context.Accounts.Remove(accountMaster);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        private void LoadDropdowns()
        {
            var departmentId = GetRequiredDepartmentId();
            ViewData["PriceTypeId"] = new SelectList(_context.PriceType.Where(c => c.IsActive && c.DepartmentId == departmentId), "Id", "PriceType");
        }

        private bool AccountMasterExists(int id)
        {
            var departmentId = GetRequiredDepartmentId();
            return _context.Accounts.Any(e => e.Id == id && e.DepartmentId == departmentId);
        }
    }
}
