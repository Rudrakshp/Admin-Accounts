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
    public class IncomeController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public IncomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Income
        [AccessAuthorize("9c0d1e2f-3a4b-5c6d-7e8f-765849304c87")]
        public async Task<IActionResult> Index()
        {
            var departmentId = GetRequiredDepartmentId();
            var applicationDbContext = _context.Incomes
                .Where(c => c.IsActive && c.DepartmentId == departmentId)
                .Include(e => e.Account)
                .OrderByDescending(e => e.CreatedDate);
                
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Income/Details/5
        [AccessAuthorize("3c4d5e6f-7a8b-9c0d-1e2f-109283748021")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departmentId = GetRequiredDepartmentId();
            var income = await _context.Incomes
                .Include(e => e.Account)
                .FirstOrDefaultAsync(m => m.Id == id && m.DepartmentId == departmentId);
                
            if (income == null)
            {
                return NotFound();
            }

            return View(income);
        }

        // GET: Income/Create
        [AccessAuthorize("5c6d7e8f-9a0b-1c2d-3e4f-876950415d98")]
        public IActionResult Create()
        {
            var departmentId = GetRequiredDepartmentId();
            ViewData["AccountId"] = new SelectList(_context.Accounts.Where(c => c.IsActive && c.DepartmentId == departmentId), "Id", "AccountName");
            return View(new Income());
        }

        // POST: Income/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AccessAuthorize("5c6d7e8f-9a0b-1c2d-3e4f-876950415d98")]
        public async Task<IActionResult> Create([Bind("IncomeSource,Date,Amount,AccountId,Notes,Id")] Income income)
        {
            var departmentId = GetRequiredDepartmentId();
            if (ModelState.IsValid)
            {
                using (var transaction = await _context.Database.BeginTransactionAsync())
                {
                    try
                    {
                        // Add the income
                        income.DepartmentId = departmentId;
                        _context.Add(income);
                        await _context.SaveChangesAsync();

                        // Get the account and update its balance
                        var account = await _context.Accounts.FirstOrDefaultAsync(a => a.Id == income.AccountId && a.DepartmentId == departmentId);
                        if (account == null)
                        {
                            ModelState.AddModelError("", "Selected account not found.");
                            ViewData["AccountId"] = new SelectList(_context.Accounts.Where(c => c.IsActive && c.DepartmentId == departmentId), "Id", "AccountName", income.AccountId);
                            return View(income);
                        }

                        // Add the income amount to the account's current balance
                        account.CurrentBalance = (account.CurrentBalance ?? 0) + income.Amount;
                        _context.Update(account);
                        await _context.SaveChangesAsync();

                        // Commit the transaction if all operations succeed
                        await transaction.CommitAsync();
                        return RedirectToAction(nameof(Index));
                    }
                    catch (Exception)
                    {
                        // Rollback the transaction if any error occurs
                        await transaction.RollbackAsync();
                        throw;
                    }
                }
            }
            ViewData["AccountId"] = new SelectList(_context.Accounts.Where(c => c.IsActive && c.DepartmentId == departmentId), "Id", "AccountName", income.AccountId);
            return View(income);
        }

        // GET: Income/Edit/5
        [AccessAuthorize("1c2d3e4f-5a6b-7c8d-9e0f-987061526e09")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departmentId = GetRequiredDepartmentId();
            var income = await _context.Incomes.FirstOrDefaultAsync(i => i.Id == id && i.DepartmentId == departmentId);
            if (income == null)
            {
                return NotFound();
            }
            ViewData["AccountId"] = new SelectList(_context.Accounts.Where(c => c.IsActive && c.DepartmentId == departmentId), "Id", "AccountName", income.AccountId);
            return View(income);
        }

        // POST: Income/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AccessAuthorize("1c2d3e4f-5a6b-7c8d-9e0f-987061526e09")]
        public async Task<IActionResult> Edit(int id, [Bind("IncomeSource,Date,Amount,AccountId,Notes,Id,CreatedDate,IsActive")] Income income)
        {
            if (id != income.Id)
            {
                return NotFound();
            }

                        var departmentId = GetRequiredDepartmentId();
            if (ModelState.IsValid)
            {
                using (var transaction = await _context.Database.BeginTransactionAsync())
                {
                    try
                    {
                        // Get the original income to calculate balance difference
                        var originalIncome = await _context.Incomes.AsNoTracking()
                            .FirstOrDefaultAsync(i => i.Id == income.Id && i.DepartmentId == departmentId);

                        if (originalIncome == null)
                        {
                            return NotFound();
                        }

                        // Update the income
                        _context.Update(income);
                        await _context.SaveChangesAsync();

                        // Calculate the difference in amount
                        var amountDifference = income.Amount - originalIncome.Amount;

                        // If account was changed or amount was changed, update the account balances
                        if (income.AccountId != originalIncome.AccountId || amountDifference != 0)
                        {
                            // Revert the original account's balance
                            var originalAccount = await _context.Accounts.FirstOrDefaultAsync(a => a.Id == originalIncome.AccountId && a.DepartmentId == departmentId);
                            if (originalAccount != null)
                            {
                                originalAccount.CurrentBalance = (originalAccount.CurrentBalance ?? 0) - originalIncome.Amount;
                                _context.Update(originalAccount);
                            }

                            // Update the new account's balance
                            var newAccount = await _context.Accounts.FirstOrDefaultAsync(a => a.Id == income.AccountId && a.DepartmentId == departmentId);
                            if (newAccount != null)
                            {
                                newAccount.CurrentBalance = (newAccount.CurrentBalance ?? 0) + income.Amount;
                                _context.Update(newAccount);
                            }

                            await _context.SaveChangesAsync();
                        }

                        await transaction.CommitAsync();
                        return RedirectToAction(nameof(Index));
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!IncomeExists(income.Id))
                        {
                            return NotFound();
                        }
                        else
                        {
                            await transaction.RollbackAsync();
                            throw;
                        }
                    }
                    catch (Exception)
                    {
                        await transaction.RollbackAsync();
                        throw;
                    }
                }
            }
            ViewData["AccountId"] = new SelectList(_context.Accounts.Where(c => c.IsActive && c.DepartmentId == departmentId), "Id", "AccountName", income.AccountId);
            return View(income);
        }

        // GET: Income/Delete/5
        [AccessAuthorize("7c8d9e0f-1a2b-3c4d-5e6f-098172637f10")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departmentId = GetRequiredDepartmentId();
            var income = await _context.Incomes
                .Include(i => i.Account)
                .FirstOrDefaultAsync(m => m.Id == id && m.DepartmentId == departmentId);
                
            if (income == null)
            {
                return NotFound();
            }

            return View(income);
        }

        // POST: Income/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [AccessAuthorize("7c8d9e0f-1a2b-3c4d-5e6f-098172637f10")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var departmentId = GetRequiredDepartmentId();
                    var income = await _context.Incomes.FirstOrDefaultAsync(i => i.Id == id && i.DepartmentId == departmentId);
                    if (income != null)
                    {
                        // Get the account and update its balance
                        var account = await _context.Accounts.FirstOrDefaultAsync(a => a.Id == income.AccountId && a.DepartmentId == departmentId);
                        if (account != null)
                        {
                            // Subtract the income amount from the account's current balance
                            account.CurrentBalance = (account.CurrentBalance ?? 0) - income.Amount;
                            _context.Update(account);
                        }

                        // Soft delete the income
                        income.IsActive = false;
                        _context.Update(income);
                        await _context.SaveChangesAsync();
                        await transaction.CommitAsync();
                    }
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
        }

        private bool IncomeExists(int id)
        {
            var departmentId = GetRequiredDepartmentId();
            return _context.Incomes.Any(e => e.Id == id && e.DepartmentId == departmentId);
        }
    }
}
