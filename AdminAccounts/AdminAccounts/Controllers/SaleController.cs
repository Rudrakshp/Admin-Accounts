using AdminAccounts.Attribute;
using AdminAccounts.Data;
using AdminAccounts.Helpers;
using AdminAccounts.Models;
using DocumentFormat.OpenXml.Bibliography;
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
    public class SaleController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public SaleController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Sale or Sale/Watch or Sale/Item
        public async Task<IActionResult> Index(string type = "Watch")
        {
            var TypeKeyMap = new Dictionary<string, string>
            {
                ["Watch"] = "9c0d1e2f-3a4b-5c6d-7e8f-76584930f887",
                ["Item"] = "9c0d1e2f-3a4b-5c6d-7e8f-210394854d32"
            };

            string menuKey;
            if (TypeKeyMap.TryGetValue(type, out menuKey))
            {
                if (!HttpContext.HasAccess(menuKey))
                {
                    return NotFound();
                }
            }
            int pageSize = 15;
            var applicationDbContext = _context.Sales
                .Where(c => c.IsActive && c.Type == type && c.DepartmentId == GetRequiredDepartmentId())
                .Include(s => s.Account)
                .Include(s => s.Party)
                .Include(s => s.PriceType)
                .OrderByDescending(s => s.CreatedDate)
                .Take(pageSize);

            ViewBag.Type = type;
            ViewBag.StartIndex = 0;
            return View(await applicationDbContext.ToListAsync());
        }

        [HttpGet]
        public async Task<IActionResult> GetMoreSales(string type, int pageIndex, int pageSize)
        {
            var applicationDbContext = _context.Sales
                .Where(c => c.IsActive && c.Type == type && c.DepartmentId == GetRequiredDepartmentId())
                .Include(s => s.Account)
                .Include(s => s.Party)
                .Include(s => s.PriceType)
                .OrderByDescending(s => s.CreatedDate)
                .Skip(pageIndex * pageSize)
                .Take(pageSize);

            ViewBag.Type = type;
            ViewBag.StartIndex = pageIndex * pageSize;
            return PartialView("_SaleTableRows", await applicationDbContext.ToListAsync());
        }

        // GET: Sale/Details/5 or Sale/Watch/Details/5 or Sale/Item/Details/5
        public async Task<IActionResult> Details(int? id, string type = "Watch")
        {
            var TypeKeyMap = new Dictionary<string, string>
            {
                ["Watch"] = "3c4d5e6f-7a8b-9c0d-1e2f-109283743c21",
                ["Item"] = "3c4d5e6f-7a8b-9c0d-1e2f-654738299176"
            };

            string menuKey;
            if (TypeKeyMap.TryGetValue(type, out menuKey))
            {
                if (!HttpContext.HasAccess(menuKey))
                {
                    return NotFound();
                }
            }
            if (id == null)
            {
                return NotFound();
            }

            var departmentId = GetRequiredDepartmentId();
            var sale = await _context.Sales
                .Include(s => s.Account)
                .Include(s => s.Party)
                .Include(s => s.PriceType)
                .Include(s => s.Items)
                    .ThenInclude(si => si.PurchaseItem)
                        .ThenInclude(pi => pi.Company)
                .Include(s => s.Items)
                    .ThenInclude(si => si.PurchaseItem)
                        .ThenInclude(pi => pi.ProductConditionType)
                .Include(s => s.Items)
                    .ThenInclude(si => si.Item)
                .FirstOrDefaultAsync(m => m.Id == id && m.DepartmentId == departmentId);
            if (sale == null)
            {
                return NotFound();
            }

            ViewBag.Type = type;
            return View(sale);
        }

        // GET: Sale/Create or Sale/Watch/Create or Sale/Item/Create
        public IActionResult Create(string type = "Watch")
        {
            var TypeKeyMap = new Dictionary<string, string>
            {
                ["Watch"] = "5c6d7e8f-9a0b-1c2d-3e4f-876950410998",
                ["Item"] = "5c6d7e8f-9a0b-1c2d-3e4f-321405965e43"
            };

            string menuKey;
            if (TypeKeyMap.TryGetValue(type, out menuKey))
            {
                if (!HttpContext.HasAccess(menuKey))
                {
                    return NotFound();
                }
            }
            LoadDropdowns();
            var lastSrNo = _context.Sales
                .Where(s => s.Type == type && s.DepartmentId == GetRequiredDepartmentId())
                .OrderByDescending(s => s.Id)
                .Select(s => s.SrNo)
                .FirstOrDefault();
            ViewBag.NextSrNo = GenerateNextSrNo(lastSrNo, type);
            ViewBag.Type = type;
            return View(new Sale());
        }

        // POST: Sale/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Date,SrNo,PartyId,PaymentType,DueDays,DueDate,AccountId,PriceTypeId,Notes,ExchangeRate,TotalAmount,PayableAmount,AdjustmentAmount,FinalAmount,Type,Id")] Sale sale, List<SaleItem> items, string type = "Watch")
        {
            var TypeKeyMap = new Dictionary<string, string>
            {
                ["Watch"] = "5c6d7e8f-9a0b-1c2d-3e4f-876950410998",
                ["Item"] = "5c6d7e8f-9a0b-1c2d-3e4f-321405965e43"
            };

            string menuKey;
            if (TypeKeyMap.TryGetValue(type, out menuKey))
            {
                if (!HttpContext.HasAccess(menuKey))
                {
                    return NotFound();
                }
            }
            if (items == null || items.Count == 0)
            {
                sale.Items = items;
                ModelState.AddModelError("Items", "At least one item is required.");
            }

            if (ModelState.IsValid)
            {
                // Set sale type
                sale.Type = type;
                sale.DepartmentId = GetRequiredDepartmentId();

                // Sanitize items based on type
                List<SaleItem> validItems;
                if (type == "Item")
                {
                    validItems = (items ?? new List<SaleItem>())
                        .Where(i => i.ItemId > 0 && i.Quantity > 0)
                        .ToList();

                    // Validate stock availability for items
                    foreach (var item in validItems)
                    {
                        if (item.ItemId.HasValue && item.Quantity.HasValue)
                        {
                            var itemMaster = await _context.Itemes.FirstOrDefaultAsync(i => i.Id == item.ItemId.Value && i.DepartmentId == GetRequiredDepartmentId());
                            if (itemMaster != null && itemMaster.CurrentStock < item.Quantity.Value)
                            {
                                sale.Items = items;
                                LoadDropdowns();
                                ViewBag.Type = type;
                                ModelState.AddModelError("Items", $"Insufficient stock for {itemMaster.ItemName}. Available: {itemMaster.CurrentStock}, Required: {item.Quantity.Value}");
                                return View(sale);
                            }
                        }
                    }
                }
                else // Watch
                {
                    validItems = (items ?? new List<SaleItem>())
                        .Where(i => i.PurchaseItemId > 0)
                        .ToList();
                }

                if (validItems.Count == 0)
                {
                    sale.Items = items;
                    LoadDropdowns();
                    ViewBag.Type = type;
                    ModelState.AddModelError("Items", "At least one item is required.");
                    return View(sale);
                }

                sale.Items = validItems;

                foreach (var item in sale.Items)
                {
                    item.PaymentStatus = "Unpaid";
                }
                sale.PaymentStatus = "Unpaid";
                _context.Add(sale);

                // ✅ UPDATE PARTY BALANCE: Only if payment type is Due
                if (sale.PaymentType == "Due")
                {
                    var party = await _context.Parties.FirstOrDefaultAsync(p => p.Id == sale.PartyId && p.DepartmentId == GetRequiredDepartmentId());
                    if (party != null)
                    {
                        // Sale Due decreases what party owes us, so SUBTRACT from balance
                        party.CurrentBalance = (party.CurrentBalance ?? 0) - sale.FinalAmount;
                    }
                }

                await _context.SaveChangesAsync();

                // ✅ UPDATE ACCOUNT BALANCE: For COD payment type
                if (sale.PaymentType == "COD" && sale.AccountId.HasValue)
                {
                    var account = await _context.Accounts.FirstOrDefaultAsync(a => a.Id == sale.AccountId.Value && a.DepartmentId == GetRequiredDepartmentId());
                    if (account != null)
                    {
                        // For sale COD, we're receiving money, so ADD PayableAmount
                        account.CurrentBalance = (account.CurrentBalance ?? 0) + sale.PayableAmount;

                        // Create payment entry for COD
                        var payment = new Payment
                        {
                            Date = sale.Date,
                            PartyId = sale.PartyId,
                            AccountId = sale.AccountId ?? 0,
                            Amount = sale.PayableAmount,
                            ExchangeRate = sale.ExchangeRate,
                            FinalAmount = sale.FinalAmount,
                            Type = "In",
                            Notes = $"COD Payment for Sale {sale.SrNo}",
                            IsActive = true,
                            DepartmentId = GetRequiredDepartmentId()
                        };
                        _context.Payments.Add(payment);
                        await _context.SaveChangesAsync();
                        sale.PaymentId = payment.Id;

                        // Update payment status for all sale items to 'Paid' for COD
                        foreach (var item in sale.Items)
                        {
                            item.PaymentStatus = "Paid";
                        }
                        sale.PaymentStatus = "Paid";
                    }
                }

                // ✅ MARK SOLD ITEMS: For Watch sales
                if (type == "Watch")
                {
                    var purchaseItemIds = validItems.Select(i => i.PurchaseItemId).ToList();
                    var purchaseItems = await _context.PurchaseItems.Where(pi => purchaseItemIds.Contains(pi.Id)).ToListAsync();
                    foreach (var pi in purchaseItems) pi.IsSold = true;
                }

                // ✅ DEDUCT ITEM STOCK: For Item sales
                if (type == "Item")
                {
                    foreach (var item in validItems)
                    {
                        if (item.ItemId.HasValue && item.Quantity.HasValue)
                        {
                            var itemMaster = await _context.Itemes.FirstOrDefaultAsync(i => i.Id == item.ItemId.Value && i.DepartmentId == GetRequiredDepartmentId());
                            if (itemMaster != null)
                            {
                                itemMaster.CurrentStock -= item.Quantity.Value;
                            }
                        }
                    }
                }

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index), new { type = type });
            }
            sale.Items = items;
            LoadDropdowns();
            ViewBag.Type = type;
            return View(sale);
        }

        // GET: Sale/Edit/5
        public async Task<IActionResult> Edit(int? id, string type = "Watch")
        {
            var TypeKeyMap = new Dictionary<string, string>
            {
                ["Watch"] = "1c2d3e4f-5a6b-7c8d-9e0f-987061521a09",
                ["Item"] = "1c2d3e4f-5a6b-7c8d-9e0f-432516076f54"
            };

            string menuKey;
            if (TypeKeyMap.TryGetValue(type, out menuKey))
            {
                if (!HttpContext.HasAccess(menuKey))
                {
                    return NotFound();
                }
            }
            if (id == null)
            {
                return NotFound();
            }

            var sale = await _context.Sales
                .Include(s => s.Items)
                    .ThenInclude(si => si.PurchaseItem)
                        .ThenInclude(pi => pi.Company)
                .Include(s => s.Items)
                    .ThenInclude(si => si.PurchaseItem)
                        .ThenInclude(pi => pi.ProductConditionType)
                .Include(s => s.Items)
                    .ThenInclude(si => si.Item)
                .FirstOrDefaultAsync(s => s.Id == id && s.DepartmentId == GetRequiredDepartmentId());

            if (sale == null)
            {
                return NotFound();
            }
            LoadDropdowns();
            ViewBag.Type = sale.Type ?? type;
            return View(sale);
        }

        // POST: Sale/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Date,SrNo,PartyId,PaymentType,DueDays,DueDate,AccountId,PriceTypeId,Notes,ExchangeRate,TotalAmount,PayableAmount,AdjustmentAmount,FinalAmount,Type,Id")] Sale sale, List<SaleItem> items, string type = "Watch")
        {
            var TypeKeyMap = new Dictionary<string, string>
            {
                ["Watch"] = "1c2d3e4f-5a6b-7c8d-9e0f-987061521a09",
                ["Item"] = "1c2d3e4f-5a6b-7c8d-9e0f-432516076f54"
            };

            string menuKey;
            if (TypeKeyMap.TryGetValue(type, out menuKey))
            {
                if (!HttpContext.HasAccess(menuKey))
                {
                    return NotFound();
                }
            }
            if (id != sale.Id)
            {
                return NotFound();
            }

            if (items == null || items.Count == 0)
            {
                sale.Items = items;
                ModelState.AddModelError("Items", "At least one item is required.");
            }

            if (ModelState.IsValid)
            {
                var existingSale = await _context.Sales
                    .Include(s => s.Items)
                        .ThenInclude(si => si.Item)
                    .FirstOrDefaultAsync(s => s.Id == id && s.DepartmentId == GetRequiredDepartmentId());

                if (existingSale == null) return NotFound();

                var saleType = existingSale.Type ?? type;

                // ✅ STORE OLD VALUES BEFORE UPDATE
                var oldPartyId = existingSale.PartyId;
                var oldFinalAmount = existingSale.FinalAmount;
                var oldPayableAmount = existingSale.PayableAmount;
                var oldPaymentType = existingSale.PaymentType;
                var oldAccountId = existingSale.AccountId;

                // Update main sale fields
                existingSale.Date = sale.Date;
                existingSale.SrNo = sale.SrNo;
                existingSale.PartyId = sale.PartyId;
                existingSale.PaymentType = sale.PaymentType;
                existingSale.DueDays = sale.DueDays;
                existingSale.DueDate = sale.DueDate;
                existingSale.AccountId = sale.AccountId;
                existingSale.PriceTypeId = sale.PriceTypeId;
                existingSale.Notes = sale.Notes;
                existingSale.ExchangeRate = sale.ExchangeRate;
                existingSale.PayableAmount = sale.PayableAmount;
                existingSale.AdjustmentAmount = sale.AdjustmentAmount;
                existingSale.FinalAmount = sale.FinalAmount;
                existingSale.TotalAmount = sale.TotalAmount;

                // Sanitize incoming items based on type
                List<SaleItem> validItems;
                if (saleType == "Item")
                {
                    validItems = (items ?? new List<SaleItem>())
                        .Where(i => i.ItemId > 0 && i.Quantity > 0)
                        .ToList();
                }
                else // Watch
                {
                    validItems = (items ?? new List<SaleItem>())
                        .Where(i => i.PurchaseItemId > 0)
                        .ToList();
                }

                if (validItems.Count == 0)
                {
                    sale.Items = items;
                    LoadDropdowns();
                    ViewBag.Type = saleType;
                    ModelState.AddModelError("Items", "At least one item is required.");
                    return View(sale);
                }

                // ✅ REVERT ITEM STOCK FOR DELETED/UPDATED ITEMS (Item type only)
                if (saleType == "Item")
                {
                    foreach (var existingItem in existingSale.Items)
                    {
                        if (existingItem.ItemId.HasValue && existingItem.Quantity.HasValue)
                        {
                            var itemMaster = await _context.Itemes.FirstOrDefaultAsync(i => i.Id == existingItem.ItemId.Value && i.DepartmentId == GetRequiredDepartmentId());
                            if (itemMaster != null)
                            {
                                // Add back the stock
                                itemMaster.CurrentStock += existingItem.Quantity.Value;
                            }
                        }
                    }
                }

                // ✅ REVERT WATCH SOLD FLAGS
                if (saleType == "Watch")
                {
                    var oldPurchaseItemIds = existingSale.Items
                        .Where(si => si.PurchaseItemId.HasValue)
                        .Select(si => si.PurchaseItemId.Value)
                        .ToList();
                    if (oldPurchaseItemIds.Count > 0)
                    {
                        var oldPurchaseItems = await _context.PurchaseItems
                            .Where(pi => oldPurchaseItemIds.Contains(pi.Id))
                            .ToListAsync();
                        foreach (var pi in oldPurchaseItems)
                        {
                            pi.IsSold = false;
                        }
                    }
                }

                // Separate items into three categories
                var existingItemIds = existingSale.Items.Select(i => i.Id).ToList();
                var incomingItemIds = validItems.Where(i => i.Id > 0).Select(i => i.Id).ToList();

                // 1. DELETE: Remove items that exist in DB but not in incoming list
                var itemsToDelete = existingSale.Items
                    .Where(ei => !incomingItemIds.Contains(ei.Id))
                    .ToList();

                _context.SaleItems.RemoveRange(itemsToDelete);

                // 2. UPDATE: Update existing items that are in both lists
                var itemsToUpdate = validItems.Where(i => i.Id > 0 && existingItemIds.Contains(i.Id)).ToList();

                foreach (var incomingItem in itemsToUpdate)
                {
                    var existingItem = existingSale.Items.FirstOrDefault(ei => ei.Id == incomingItem.Id);

                    if (existingItem != null)
                    {
                        if (saleType == "Item")
                        {
                            existingItem.ItemId = incomingItem.ItemId;
                            existingItem.Quantity = incomingItem.Quantity;
                            existingItem.Rate = incomingItem.Rate;
                            existingItem.Price = incomingItem.Price;
                        }
                        else // Watch
                        {
                            existingItem.PurchaseItemId = incomingItem.PurchaseItemId;
                            existingItem.Price = incomingItem.Price;
                        }

                        _context.Entry(existingItem).State = EntityState.Modified;
                    }
                }

                // 3. ADD: Add new items (items with Id = 0)
                var newItems = validItems.Where(i => i.Id == 0).ToList();

                foreach (var newItem in newItems)
                {
                    newItem.SaleId = id;
                    _context.SaleItems.Add(newItem);
                }

                if (sale.PaymentType == "COD")
                {
                    foreach (var item in existingSale.Items)
                    {
                        item.PaymentStatus = "Paid";
                    }
                    existingSale.PaymentStatus = "Paid";
                }
                else
                {
                    foreach (var item in existingSale.Items)
                    {
                        item.PaymentStatus = "Unpaid";
                    }
                    existingSale.PaymentStatus = "Unpaid";
                }

                // ✅ REVERT OLD BALANCES
                // Revert old party balance (if was Due)
                if (oldPaymentType == "Due")
                {
                    var oldParty = await _context.Parties.FirstOrDefaultAsync(p => p.Id == oldPartyId && p.DepartmentId == GetRequiredDepartmentId());
                    if (oldParty != null)
                    {
                        oldParty.CurrentBalance = (oldParty.CurrentBalance ?? 0) + oldFinalAmount;
                    }
                }

                // Revert old account balance (if was COD)
                if (oldPaymentType == "COD" && oldAccountId.HasValue)
                {
                    var oldAccount = await _context.Accounts.FirstOrDefaultAsync(a => a.Id == oldAccountId.Value && a.DepartmentId == GetRequiredDepartmentId());
                    if (oldAccount != null)
                    {
                        oldAccount.CurrentBalance = (oldAccount.CurrentBalance ?? 0) - oldPayableAmount;
                    }

                    // Remove old payment entry
                    var oldPayment = await _context.Payments
                        .FirstOrDefaultAsync(p => p.Id == existingSale.PaymentId && p.DepartmentId == GetRequiredDepartmentId());
                    if (oldPayment != null)
                    {
                        _context.Payments.Remove(oldPayment);
                    }
                }

                // ✅ APPLY NEW BALANCES
                // Apply new party balance (if is Due)
                if (sale.PaymentType == "Due")
                {
                    var newParty = await _context.Parties.FirstOrDefaultAsync(p => p.Id == sale.PartyId && p.DepartmentId == GetRequiredDepartmentId());
                    if (newParty != null)
                    {
                        newParty.CurrentBalance = (newParty.CurrentBalance ?? 0) - sale.FinalAmount;
                    }
                }

                // Apply new account balance (if is COD)
                if (sale.PaymentType == "COD" && sale.AccountId.HasValue)
                {
                    var newAccount = await _context.Accounts.FirstOrDefaultAsync(a => a.Id == sale.AccountId.Value && a.DepartmentId == GetRequiredDepartmentId());
                    if (newAccount != null)
                    {
                        newAccount.CurrentBalance = (newAccount.CurrentBalance ?? 0) + sale.PayableAmount;

                        // Create new payment entry for COD
                        var payment = new Payment
                        {
                            Date = sale.Date,
                            PartyId = sale.PartyId,
                            AccountId = sale.AccountId ?? 0,
                            Amount = sale.PayableAmount,
                            ExchangeRate = sale.ExchangeRate,
                            FinalAmount = sale.FinalAmount,
                            Type = "In",
                            Notes = $"COD Payment for Sale {sale.SrNo}",
                            IsActive = true,
                            DepartmentId = GetRequiredDepartmentId()
                        };
                        _context.Payments.Add(payment);
                        await _context.SaveChangesAsync();
                        existingSale.PaymentId = payment.Id;
                    }
                }

                // ✅ APPLY NEW WATCH SOLD FLAGS
                if (saleType == "Watch")
                {
                    var newPurchaseItemIds = validItems
                        .Where(i => i.PurchaseItemId.HasValue)
                        .Select(i => i.PurchaseItemId.Value)
                        .ToList();
                    if (newPurchaseItemIds.Count > 0)
                    {
                        var newPurchaseItems = await _context.PurchaseItems
                            .Where(pi => newPurchaseItemIds.Contains(pi.Id))
                            .ToListAsync();
                        foreach (var pi in newPurchaseItems)
                        {
                            pi.IsSold = true;
                        }
                    }
                }

                // ✅ APPLY NEW ITEM STOCK DEDUCTIONS (Item type only)
                if (saleType == "Item")
                {
                    foreach (var item in validItems)
                    {
                        if (item.ItemId.HasValue && item.Quantity.HasValue)
                        {
                            var itemMaster = await _context.Itemes.FirstOrDefaultAsync(i => i.Id == item.ItemId.Value && i.DepartmentId == GetRequiredDepartmentId());
                            if (itemMaster != null)
                            {
                                itemMaster.CurrentStock -= item.Quantity.Value;
                            }
                        }
                    }
                }

                // Save all changes in one transaction
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index), new { type = saleType });
            }

            // Keep posted items for redisplay
            sale.Items = items;
            LoadDropdowns();
            ViewBag.Type = type;
            return View(sale);
        }

        // GET: Sale/Delete/5
        public async Task<IActionResult> Delete(int? id, string type = "Watch")
        {
            var TypeKeyMap = new Dictionary<string, string>
            {
                ["Watch"] = "7c8d9e0f-1a2b-3c4d-5e6f-098172632b10",
                ["Item"] = "7c8d9e0f-1a2b-3c4d-5e6f-543627188065"
            };

            string menuKey;
            if (TypeKeyMap.TryGetValue(type, out menuKey))
            {
                if (!HttpContext.HasAccess(menuKey))
                {
                    return NotFound();
                }
            }
            if (id == null)
            {
                return NotFound();
            }

            var sale = await _context.Sales
                .Include(s => s.Account)
                .Include(s => s.Party)
                .Include(s => s.PriceType)
                .Include(s => s.Items)
                    .ThenInclude(si => si.PurchaseItem)
                        .ThenInclude(pi => pi.Company)
                .Include(s => s.Items)
                    .ThenInclude(si => si.PurchaseItem)
                        .ThenInclude(pi => pi.ProductConditionType)
                .Include(s => s.Items)
                    .ThenInclude(si => si.Item)
                .FirstOrDefaultAsync(m => m.Id == id && m.DepartmentId == GetRequiredDepartmentId());
            if (sale == null)
            {
                return NotFound();
            }

            ViewBag.Type = type;
            return View(sale);
        }

        // POST: Sale/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, string type = "Watch")
        {
            var TypeKeyMap = new Dictionary<string, string>
            {
                ["Watch"] = "7c8d9e0f-1a2b-3c4d-5e6f-098172632b10",
                ["Item"] = "7c8d9e0f-1a2b-3c4d-5e6f-543627188065"
            };

            string menuKey;
            if (TypeKeyMap.TryGetValue(type, out menuKey))
            {
                if (!HttpContext.HasAccess(menuKey))
                {
                    return NotFound();
                }
            }
            var sale = await _context.Sales
                .Include(s => s.Items)
                .FirstOrDefaultAsync(s => s.Id == id && s.DepartmentId == GetRequiredDepartmentId());
            if (sale != null)
            {
                var saleType = sale.Type ?? type;

                // ✅ REVERT PARTY BALANCE: Only if payment type was Due
                if (sale.PaymentType == "Due")
                {
                    var party = await _context.Parties.FirstOrDefaultAsync(p => p.Id == sale.PartyId && p.DepartmentId == GetRequiredDepartmentId());
                    if (party != null)
                    {
                        party.CurrentBalance = (party.CurrentBalance ?? 0) + sale.FinalAmount;
                    }
                }

                // ✅ REVERT ACCOUNT BALANCE: For COD payment type
                if (sale.PaymentType == "COD" && sale.AccountId.HasValue)
                {
                    var account = await _context.Accounts.FirstOrDefaultAsync(a => a.Id == sale.AccountId.Value && a.DepartmentId == GetRequiredDepartmentId());
                    if (account != null)
                    {
                        // Subtract the PayableAmount from account when deleting sale
                        account.CurrentBalance = (account.CurrentBalance ?? 0) - sale.PayableAmount;

                        // Remove payment entry
                        var payment = await _context.Payments
                            .FirstOrDefaultAsync(p => p.Id == sale.PaymentId && p.DepartmentId == GetRequiredDepartmentId());
                        if (payment != null)
                        {
                            _context.Payments.Remove(payment);
                        }
                    }
                }

                // ✅ REVERT WATCH SOLD FLAGS
                if (saleType == "Watch")
                {
                    var ids = sale.Items?.Select(si => si.PurchaseItemId).Where(id => id.HasValue).Select(id => id.Value).ToList() ?? new List<int>();
                    if (ids.Count > 0)
                    {
                        var pis = await _context.PurchaseItems.Where(pi => ids.Contains(pi.Id)).ToListAsync();
                        foreach (var pi in pis) pi.IsSold = false;
                    }
                }

                // ✅ REVERT ITEM STOCK: For Item sales
                if (saleType == "Item")
                {
                    foreach (var item in sale.Items)
                    {
                        if (item.ItemId.HasValue && item.Quantity.HasValue)
                        {
                            var itemMaster = await _context.Itemes.FirstOrDefaultAsync(i => i.Id == item.ItemId.Value && i.DepartmentId == GetRequiredDepartmentId());
                            if (itemMaster != null)
                            {
                                // Add back the sold quantity
                                itemMaster.CurrentStock += item.Quantity.Value;
                            }
                        }
                    }
                }

                sale.IsActive = false;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index), new { type = type });
        }

        private bool SaleExists(int id)
        {
            var departmentId = GetRequiredDepartmentId();
            return _context.Sales.Any(e => e.Id == id && e.DepartmentId == departmentId);
        }

        private void LoadDropdowns()
        {
            var accounts = _context.Accounts
             .Include(a => a.PriceType)
             .Where(a => a.IsActive && a.DepartmentId == GetRequiredDepartmentId())
             .Select(a => new
             {
                 a.Id,
                 DisplayText = a.AccountName + " - " + a.PriceType.PriceType
             })
             .ToList();
            ViewData["AccountId"] = new SelectList(accounts, "Id", "DisplayText");
            ViewData["PartyId"] = new SelectList(_context.Parties.Where(c => c.IsActive && c.DepartmentId == GetRequiredDepartmentId()), "Id", "PartyName");
            ViewData["PriceTypeId"] = new SelectList(_context.PriceType.Where(c => c.IsActive && c.DepartmentId == GetRequiredDepartmentId()), "Id", "PriceType");
            var available = _context.PurchaseItems
                .Include(pi => pi.Company)
                .Include(pi => pi.ProductConditionType)
                .Include(pi => pi.Purchase)
                .Where(pi => pi.IsActive && !pi.IsSold && pi.Purchase.IsActive && pi.Purchase.Type == "Watch" && pi.Purchase.DepartmentId == GetRequiredDepartmentId())
                .Select(pi => new
                {
                    pi.Id,
                    Text = ($"{pi.ReferenceNo} - {pi.ModelNo} - {pi.SerialNo} - {pi.Company.CompanyName} - {pi.ProductConditionType.Name} - {pi.ManufacturingDate}")
                })
                .ToList();
            ViewBag.AvailablePurchaseItems = new SelectList(available, "Id", "Text");
            ViewBag.Items = new SelectList(_context.Itemes.Where(i => i.IsActive && i.DepartmentId == GetRequiredDepartmentId()), "Id", "ItemName");
        }

        private string GenerateNextSrNo(string lastSrNo, string type)
        {
            var prefix = type == "Item" ? "SAL-I" : "SAL-W";
            if (string.IsNullOrEmpty(lastSrNo)) return $"{prefix}-0001";
            var parts = lastSrNo.Split('-');
            if (parts.Length == 3 && int.TryParse(parts[2], out int number))
            {
                return $"{prefix}-{(number + 1).ToString("D4")}";
            }
            return $"{prefix}-0001";
        }
    }
}