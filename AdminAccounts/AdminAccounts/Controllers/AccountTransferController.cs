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
    public class AccountTransferController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public AccountTransferController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: AccountTransfer
        [AccessAuthorize("9c0d1e2f-3a4b-5c6d-7e8f-76584930e687")]
        public async Task<IActionResult> Index()
        {
            //var departmentId = GetRequiredDepartmentId();

            //var applicationDbContext = _context.AccountTransfers
            //.Where(c => c.IsActive && c.DepartmentId == departmentId)
            //.Include(a => a.FromAccount)
            //    .ThenInclude(f => f.Department)
            //.Include(a => a.ToAccount)
            //    .ThenInclude(t => t.Department)
            //.Include(a => a.Department)
            //.OrderByDescending(a => a.CreatedDate);
            //return View(await applicationDbContext.ToListAsync());

            var departmentId = GetRequiredDepartmentId();

            var applicationDbContext = _context.AccountTransfers
            .Where(c => c.IsActive)
            .Include(a => a.FromAccount)
                .ThenInclude(f => f.Department)
            .Include(a => a.ToAccount)
                .ThenInclude(t => t.Department)
            .Include(a => a.Department)
            .Where(a => a.FromAccount.DepartmentId == departmentId || a.ToAccount.DepartmentId == departmentId)
            .OrderByDescending(a => a.CreatedDate);
            return View(await applicationDbContext.ToListAsync());

        }

        // GET: AccountTransfer/Details/5
        [AccessAuthorize("3c4d5e6f-7a8b-9c0d-1e2f-109283742a21")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departmentId = GetRequiredDepartmentId();
            var accountTransfer = await _context.AccountTransfers
                .Include(a => a.FromAccount)
                    .ThenInclude(f => f.Department)
                .Include(a => a.ToAccount)
                    .ThenInclude(f => f.Department)
                .FirstOrDefaultAsync(m => m.Id == id && m.DepartmentId == departmentId);
            if (accountTransfer == null)
            {
                return NotFound();
            }

            return View(accountTransfer);
        }

        // GET: AccountTransfer/Create
        [AccessAuthorize("5c6d7e8f-9a0b-1c2d-3e4f-87695041f798")]
        public IActionResult Create()
        {
            var departmentId = GetRequiredDepartmentId();
            if (IsAdmin())
            {
                var accounts = _context.Accounts
                    .Include(a => a.PriceType)
                    .Where(a => a.IsActive)
                    .Select(a => new
                    {
                        a.Id,
                        DisplayText = a.DepartmentId + "-" + a.Department.DepartmentName + " -> " + a.AccountName + " - " + a.PriceType.PriceType
                    })
                    .ToList();
                ViewData["FromAccountId"] = new SelectList(accounts, "Id", "DisplayText");
                ViewData["ToAccountId"] = new SelectList(accounts, "Id", "DisplayText");
            }
            else
            {
                var accounts = _context.Accounts
                .Include(a => a.PriceType)
                .Where(a => a.IsActive && a.DepartmentId == departmentId)
                .Select(a => new
                {
                    a.Id,
                    DisplayText = a.AccountName + " - " + a.PriceType.PriceType
                })
                .ToList();
                ViewData["FromAccountId"] = new SelectList(accounts, "Id", "DisplayText");
                ViewData["ToAccountId"] = new SelectList(accounts, "Id", "DisplayText");
            }
            return View(new AccountTransfer());
        }

        // POST: AccountTransfer/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AccessAuthorize("5c6d7e8f-9a0b-1c2d-3e4f-87695041f798")]
        public async Task<IActionResult> Create([Bind("FromAccountId,ToAccountId,Amount,FinalAmount,ExchangeRate,Date,Notes,Id")] AccountTransfer accountTransfer)
        {
            var departmentId = GetRequiredDepartmentId();
            // If we got this far, something failed; redisplay form
            if (IsAdmin())
            {
                var accounts = _context.Accounts
                    .Include(a => a.PriceType)
                    .Where(a => a.IsActive)
                    .Select(a => new
                    {
                        a.Id,
                        DisplayText = a.DepartmentId + "-" + a.Department.DepartmentName + " -> " + a.AccountName + " - " + a.PriceType.PriceType
                    })
                    .ToList();

                ViewData["FromAccountId"] = new SelectList(accounts, "Id", "DisplayText", accountTransfer.FromAccountId);
                ViewData["ToAccountId"] = new SelectList(accounts, "Id", "DisplayText", accountTransfer.ToAccountId);
            }
            else
            {
                var accounts = _context.Accounts
                    .Include(a => a.PriceType)
                    .Where(a => a.IsActive && a.DepartmentId == departmentId)
                    .Select(a => new
                    {
                        a.Id,
                        DisplayText = a.AccountName + " - " + a.PriceType.PriceType
                    })
                    .ToList();

                ViewData["FromAccountId"] = new SelectList(accounts, "Id", "DisplayText", accountTransfer.FromAccountId);
                ViewData["ToAccountId"] = new SelectList(accounts, "Id", "DisplayText", accountTransfer.ToAccountId);
            }




            if (ModelState.IsValid)
            {
                using (var transaction = await _context.Database.BeginTransactionAsync())
                {
                    try
                    {
                        // Get the accounts with proper locking
                        var fromAccount = await _context.Accounts
                            .Where(a => a.Id == accountTransfer.FromAccountId && (IsAdmin() || a.DepartmentId == departmentId))
                            .FirstOrDefaultAsync();

                        var toAccount = await _context.Accounts
                            .Where(a => a.Id == accountTransfer.ToAccountId && (IsAdmin() || a.DepartmentId == departmentId))
                            .FirstOrDefaultAsync();

                        if (fromAccount == null || toAccount == null)
                        {
                            ModelState.AddModelError("", "One or both accounts not found.");
                            return View(accountTransfer);
                        }

                        // Check if from account has sufficient balance
                        if (fromAccount.CurrentBalance < accountTransfer.Amount)
                        {
                            ModelState.AddModelError("Amount", "Insufficient balance in the source account.");
                            return View(accountTransfer);
                        }

                        // Update balances
                        fromAccount.CurrentBalance -= accountTransfer.Amount;
                        toAccount.CurrentBalance += accountTransfer.FinalAmount;

                        // Set created date, department and save
                        accountTransfer.DepartmentId = departmentId;
                        accountTransfer.CreatedDate = DateTime.Now;
                        accountTransfer.IsActive = true;

                        _context.Add(accountTransfer);
                        await _context.SaveChangesAsync();
                        await transaction.CommitAsync();

                        return RedirectToAction(nameof(Index));
                    }
                    catch (Exception)
                    {
                        await transaction.RollbackAsync();
                        ModelState.AddModelError("", "An error occurred while processing the transfer.");
                    }
                }
            }


            return View(accountTransfer);
        }

        // GET: AccountTransfer/Edit/5
        [AccessAuthorize("1c2d3e4f-5a6b-7c8d-9e0f-987061520809")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departmentId = GetRequiredDepartmentId();
            var accountTransfer = await _context.AccountTransfers
                .FirstOrDefaultAsync(a => a.Id == id && a.DepartmentId == departmentId);
            if (accountTransfer == null)
            {
                return NotFound();
            }
            if (IsAdmin())
            {
                var accounts = _context.Accounts
                    .Include(a => a.PriceType)
                    .Where(a => a.IsActive)
                    .Select(a => new
                    {
                        a.Id,
                        DisplayText = a.DepartmentId + "-" + a.Department.DepartmentName + " -> " + a.AccountName + " - " + a.PriceType.PriceType
                    })
                    .ToList();
                ViewData["FromAccountId"] = new SelectList(accounts, "Id", "DisplayText");
                ViewData["ToAccountId"] = new SelectList(accounts, "Id", "DisplayText");
            }
            else
            {
                var accounts = _context.Accounts
                .Include(a => a.PriceType)
                .Where(a => a.IsActive && a.DepartmentId == departmentId)
                .Select(a => new
                {
                    a.Id,
                    DisplayText = a.AccountName + " - " + a.PriceType.PriceType
                })
                .ToList();
                ViewData["FromAccountId"] = new SelectList(accounts, "Id", "DisplayText");
                ViewData["ToAccountId"] = new SelectList(accounts, "Id", "DisplayText");
            }
            return View(accountTransfer);
        }

        // POST: AccountTransfer/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AccessAuthorize("1c2d3e4f-5a6b-7c8d-9e0f-987061520809")]
        public async Task<IActionResult> Edit(int id, [Bind("FromAccountId,ToAccountId,Amount,FinalAmount,ExchangeRate,Date,Notes,Id")] AccountTransfer accountTransfer)
        {
            if (id != accountTransfer.Id)
            {
                return NotFound();
            }

            var departmentId = GetRequiredDepartmentId();
            if (IsAdmin())
            {
                var accounts = _context.Accounts
                    .Include(a => a.PriceType)
                    .Where(a => a.IsActive)
                    .Select(a => new
                    {
                        a.Id,
                        DisplayText = a.DepartmentId + "-" + a.Department.DepartmentName + " -> " + a.AccountName + " - " + a.PriceType.PriceType
                    })
                    .ToList();

                ViewData["FromAccountId"] = new SelectList(accounts, "Id", "DisplayText", accountTransfer.FromAccountId);
                ViewData["ToAccountId"] = new SelectList(accounts, "Id", "DisplayText", accountTransfer.ToAccountId);
            }
            else
            {
                var accounts = _context.Accounts
                    .Include(a => a.PriceType)
                    .Where(a => a.IsActive && a.DepartmentId == departmentId)
                    .Select(a => new
                    {
                        a.Id,
                        DisplayText = a.AccountName + " - " + a.PriceType.PriceType
                    })
                    .ToList();

                ViewData["FromAccountId"] = new SelectList(accounts, "Id", "DisplayText", accountTransfer.FromAccountId);
                ViewData["ToAccountId"] = new SelectList(accounts, "Id", "DisplayText", accountTransfer.ToAccountId);
            }
            if (ModelState.IsValid)
            {
                using (var transaction = await _context.Database.BeginTransactionAsync())
                {
                    try
                    {
                        var existingTransfer = await _context.AccountTransfers
                            .AsNoTracking()
                            .FirstOrDefaultAsync(t => t.Id == id && (IsAdmin() || t.DepartmentId == departmentId));

                        if (existingTransfer == null)
                        {
                            return NotFound();
                        }

                        // Get the old accounts to reverse the previous transaction
                        var oldFromAccount = await _context.Accounts
                            .FirstOrDefaultAsync(a => a.Id == existingTransfer.FromAccountId && (IsAdmin() || a.DepartmentId == departmentId));
                        var oldToAccount = await _context.Accounts
                            .FirstOrDefaultAsync(a => a.Id == existingTransfer.ToAccountId && (IsAdmin() || a.DepartmentId == departmentId));

                        // Get the new accounts for the updated transaction
                        var newFromAccount = await _context.Accounts
                            .FirstOrDefaultAsync(a => a.Id == accountTransfer.FromAccountId && (IsAdmin() || a.DepartmentId == departmentId));
                        var newToAccount = await _context.Accounts
                            .FirstOrDefaultAsync(a => a.Id == accountTransfer.ToAccountId && (IsAdmin() || a.DepartmentId == departmentId));

                        if (oldFromAccount == null || oldToAccount == null || newFromAccount == null || newToAccount == null)
                        {
                            ModelState.AddModelError("", "One or more accounts not found.");
                            return View(accountTransfer);
                        }

                        // Reverse the old transaction
                        oldFromAccount.CurrentBalance += existingTransfer.Amount;
                        oldToAccount.CurrentBalance -= existingTransfer.FinalAmount;

                        // Check if new from account has sufficient balance
                        if (newFromAccount.CurrentBalance < accountTransfer.Amount)
                        {
                            await transaction.RollbackAsync();
                            ModelState.AddModelError("Amount", "Insufficient balance in the source account.");
                            return View(accountTransfer);
                        }

                        // Apply the new transaction
                        newFromAccount.CurrentBalance -= accountTransfer.Amount;
                        newToAccount.CurrentBalance += accountTransfer.FinalAmount;

                        // Preserve required fields from existing record
                        accountTransfer.DepartmentId = existingTransfer.DepartmentId;
                        accountTransfer.CreatedDate = existingTransfer.CreatedDate;
                        accountTransfer.IsActive = existingTransfer.IsActive;

                        // Update the transfer record
                        _context.Update(accountTransfer);
                        await _context.SaveChangesAsync();
                        await transaction.CommitAsync();

                        return RedirectToAction(nameof(Index));
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!AccountTransferExists(accountTransfer.Id))
                        {
                            return NotFound();
                        }
                        else
                        {
                            throw;
                        }
                    }
                    catch (Exception ex)
                    {
                        await transaction.RollbackAsync();
                        ModelState.AddModelError("", "An error occurred while updating the transfer.");
                    }
                }
            }

            return View(accountTransfer);
        }

        // GET: AccountTransfer/Delete/5
        [AccessAuthorize("7c8d9e0f-1a2b-3c4d-5e6f-098172631910")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departmentId = GetRequiredDepartmentId();
            var accountTransfer = await _context.AccountTransfers
                .Include(a => a.FromAccount)
                    .ThenInclude(f => f.Department)
                .Include(a => a.ToAccount)
                    .ThenInclude(f => f.Department)
                .FirstOrDefaultAsync(m => m.Id == id && m.DepartmentId == departmentId);
            if (accountTransfer == null)
            {
                return NotFound();
            }

            return View(accountTransfer);
        }

        // POST: AccountTransfer/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [AccessAuthorize("7c8d9e0f-1a2b-3c4d-5e6f-098172631910")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var departmentId = GetRequiredDepartmentId();
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var accountTransfer = await _context.AccountTransfers
                        .FirstOrDefaultAsync(a => a.Id == id && a.DepartmentId == departmentId);
                    if (accountTransfer == null)
                    {
                        return NotFound();
                    }

                    // Get the accounts
                    var fromAccount = await _context.Accounts
                        .FirstOrDefaultAsync(a => a.Id == accountTransfer.FromAccountId && (a.DepartmentId == departmentId || departmentId == 1));
                    var toAccount = await _context.Accounts
                        .FirstOrDefaultAsync(a => a.Id == accountTransfer.ToAccountId && (a.DepartmentId == departmentId || departmentId == 1));

                    if (fromAccount == null || toAccount == null)
                    {
                        ModelState.AddModelError("", "One or both accounts not found.");
                        return RedirectToAction(nameof(Index));
                    }

                    // Check if there's enough balance in the to account to reverse the transfer
                    if (toAccount.CurrentBalance < accountTransfer.FinalAmount)
                    {
                        ModelState.AddModelError("", "Cannot delete transfer: Insufficient balance in the destination account to reverse the transaction.");
                        return RedirectToAction(nameof(Index));
                    }

                    // Reverse the transaction
                    fromAccount.CurrentBalance += accountTransfer.Amount;
                    toAccount.CurrentBalance -= accountTransfer.FinalAmount;

                    // Mark as inactive instead of deleting
                    accountTransfer.IsActive = false;

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync();
                    ModelState.AddModelError("", "An error occurred while deleting the transfer.");
                    return RedirectToAction(nameof(Delete), new { id });
                }
            }
        }

        private bool AccountTransferExists(int id)
        {
            var departmentId = GetRequiredDepartmentId();
            return _context.AccountTransfers.Any(e => e.Id == id && (IsAdmin() || e.DepartmentId == departmentId));
        }

        //private bool AccountTransferExists(int id)
        //{
        //    return _context.AccountTransfers.Any(e => e.Id == id);
        //}
    }
}
