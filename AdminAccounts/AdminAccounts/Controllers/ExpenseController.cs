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
    public class ExpenseController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public ExpenseController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Expense
        [AccessAuthorize("9c0d1e2f-3a4b-5c6d-7e8f-210394859132")]
        public async Task<IActionResult> Index()
        {
            var departmentId = GetRequiredDepartmentId();
            var applicationDbContext = _context.Expenses
                .Where(c => c.IsActive && c.DepartmentId == departmentId)
                .Include(e => e.Account)
                .OrderByDescending(e => e.CreatedDate);
                
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Expense/Details/5
        [AccessAuthorize("3c4d5e6f-7a8b-9c0d-1e2f-65473829d576")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departmentId = GetRequiredDepartmentId();
            var expense = await _context.Expenses
                .Include(e => e.Account)
                .FirstOrDefaultAsync(m => m.Id == id && m.DepartmentId == departmentId);
            if (expense == null)
            {
                return NotFound();
            }

            return View(expense);
        }

        // GET: Expense/Create
        [AccessAuthorize("5c6d7e8f-9a0b-1c2d-3e4f-32140596a243")]
        public IActionResult Create()
        {
            var departmentId = GetRequiredDepartmentId();
            ViewData["AccountId"] = new SelectList(_context.Accounts.Where(c => c.IsActive && c.DepartmentId == departmentId), "Id", "AccountName");
            return View(new Expense());
        }

        // POST: Expense/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AccessAuthorize("5c6d7e8f-9a0b-1c2d-3e4f-32140596a243")]
        public async Task<IActionResult> Create([Bind("ExpenseName,Date,Amount,AccountId,Notes,Id")] Expense expense)
        {
            var departmentId = GetRequiredDepartmentId();
            if (ModelState.IsValid)
            {
                using (var transaction = await _context.Database.BeginTransactionAsync())
                {
                    try
                    {
                        // Add the expense
                        expense.DepartmentId = departmentId;
                        _context.Add(expense);
                        await _context.SaveChangesAsync();

                        // Get the account and update its balance
                        var account = await _context.Accounts.FirstOrDefaultAsync(a => a.Id == expense.AccountId && a.DepartmentId == departmentId);
                        if (account == null)
                        {
                            ModelState.AddModelError("", "Selected account not found.");
                            ViewData["AccountId"] = new SelectList(_context.Accounts, "Id", "AccountName", expense.AccountId);
                            return View(expense);
                        }

                        // Deduct the expense amount from the account's current balance
                        account.CurrentBalance = (account.CurrentBalance ?? 0) - expense.Amount;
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
                        ModelState.AddModelError("", "An error occurred while processing your request.");
                        ViewData["AccountId"] = new SelectList(_context.Accounts.Where(c => c.IsActive && c.DepartmentId == departmentId), "Id", "AccountName", expense.AccountId);
                        return View(expense);
                    }
                }
            }
            ViewData["AccountId"] = new SelectList(_context.Accounts.Where(c => c.IsActive && c.DepartmentId == departmentId), "Id", "AccountName", expense.AccountId);
            return View(expense);
        }

        // GET: Expense/Edit/5
        [AccessAuthorize("1c2d3e4f-5a6b-7c8d-9e0f-43251607b354")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departmentId = GetRequiredDepartmentId();
            var expense = await _context.Expenses.FirstOrDefaultAsync(e => e.Id == id && e.DepartmentId == departmentId);
            if (expense == null)
            {
                return NotFound();
            }
            ViewData["AccountId"] = new SelectList(_context.Accounts.Where(c => c.IsActive && c.DepartmentId == departmentId), "Id", "AccountName", expense.AccountId);
            return View(expense);
        }

        // POST: Expense/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AccessAuthorize("1c2d3e4f-5a6b-7c8d-9e0f-43251607b354")]
        public async Task<IActionResult> Edit(int id, [Bind("ExpenseName,Date,Amount,AccountId,Notes,Id")] Expense expense)
        {
            if (id != expense.Id)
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
                        var existingExpense = await _context.Expenses.FirstOrDefaultAsync(e => e.Id == id && e.DepartmentId == departmentId);
                        if (existingExpense == null) return NotFound();

                        // Get the original values before any changes
                        var originalAmount = existingExpense.Amount;
                        var originalAccountId = existingExpense.AccountId;

                        // Update the expense with new values
                        existingExpense.ExpenseName = expense.ExpenseName;
                        existingExpense.Date = expense.Date;
                        existingExpense.Notes = expense.Notes;
                        existingExpense.Amount = expense.Amount;
                        existingExpense.AccountId = expense.AccountId;

                        // Get the original account and add back the original amount
                        var originalAccount = await _context.Accounts.FirstOrDefaultAsync(a => a.Id == originalAccountId && a.DepartmentId == departmentId);
                        if (originalAccount != null)
                        {
                            originalAccount.CurrentBalance = (originalAccount.CurrentBalance ?? 0) + originalAmount;
                            _context.Update(originalAccount);
                        }

                        // Get the new account and deduct the new amount
                        var newAccount = await _context.Accounts.FirstOrDefaultAsync(a => a.Id == expense.AccountId && a.DepartmentId == departmentId);
                        if (newAccount == null)
                        {
                            await transaction.RollbackAsync();
                            ModelState.AddModelError("", "Selected account not found.");
                            ViewData["AccountId"] = new SelectList(_context.Accounts, "Id", "AccountName", expense.AccountId);
                            return View(expense);
                        }

                        newAccount.CurrentBalance = (newAccount.CurrentBalance ?? 0) - expense.Amount;
                        _context.Update(newAccount);

                        await _context.SaveChangesAsync();
                        await transaction.CommitAsync();
                        return RedirectToAction(nameof(Index));
                    }
                    catch (Exception)
                    {
                        await transaction.RollbackAsync();
                        ModelState.AddModelError("", "An error occurred while updating the expense.");
                        ViewData["AccountId"] = new SelectList(_context.Accounts.Where(c => c.IsActive && c.DepartmentId == departmentId), "Id", "AccountName", expense.AccountId);
                        return View(expense);
                    }
                }
            }
            ViewData["AccountId"] = new SelectList(_context.Accounts.Where(c => c.IsActive && c.DepartmentId == departmentId), "Id", "AccountName", expense.AccountId);
            return View(expense);
        }

        // GET: Expense/Delete/5
        [AccessAuthorize("7c8d9e0f-1a2b-3c4d-5e6f-54362718c465")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departmentId = GetRequiredDepartmentId();
            var expense = await _context.Expenses
                .Include(e => e.Account)
                .FirstOrDefaultAsync(m => m.Id == id && m.DepartmentId == departmentId);
            if (expense == null)
            {
                return NotFound();
            }

            return View(expense);
        }

        // POST: Expense/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [AccessAuthorize("7c8d9e0f-1a2b-3c4d-5e6f-54362718c465")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var departmentId = GetRequiredDepartmentId();
                    var expense = await _context.Expenses
                        .Include(e => e.Account)
                        .FirstOrDefaultAsync(e => e.Id == id && e.DepartmentId == departmentId);

                    if (expense == null)
                    {
                        return NotFound();
                    }

                    // Add the expense amount back to the account's balance
                    var account = await _context.Accounts.FirstOrDefaultAsync(a => a.Id == expense.AccountId && a.DepartmentId == departmentId);
                    if (account != null)
                    {
                        account.CurrentBalance = (account.CurrentBalance ?? 0) + expense.Amount;
                        _context.Update(account);
                    }

                    _context.Expenses.Remove(expense);
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync();
                    ModelState.AddModelError("", "An error occurred while deleting the expense.");
                    return RedirectToAction(nameof(Index));
                }
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ExpenseExists(int id)
        {
            var departmentId = GetRequiredDepartmentId();
            return _context.Expenses.Any(e => e.Id == id && e.DepartmentId == departmentId);
        }
    }
}
