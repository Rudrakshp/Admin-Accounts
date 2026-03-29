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
    public class PurchaseController : BaseController
    {
        private readonly ApplicationDbContext _context;

        public PurchaseController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Purchase or Purchase/Watch or Purchase/Item
        public async Task<IActionResult> Index(string type = "Watch")
        {
            var TypeKeyMap = new Dictionary<string, string>
            {
                ["Watch"] = "9c0d1e2f-3a4b-5c6d-7e8f-765849305e87",
                ["Item"] = "9c0d1e2f-3a4b-5c6d-7e8f-21039485a332"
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
            var departmentId = GetRequiredDepartmentId();
            var applicationDbContext = _context.Purchases
                .Where(c => c.IsActive && c.Type == type && c.DepartmentId == departmentId)
                .Include(p => p.Account)
                .Include(p => p.Party)
                .Include(p => p.PriceType)
                .OrderByDescending(p => p.CreatedDate)
                .Take(pageSize);

            ViewBag.Type = type;
            ViewBag.StartIndex = 0;
            return View(await applicationDbContext.ToListAsync());
        }

        [HttpGet]
        public async Task<IActionResult> GetMorePurchases(string type, int pageIndex, int pageSize)
        {
            var TypeKeyMap = new Dictionary<string, string>
            {
                ["Watch"] = "9c0d1e2f-3a4b-5c6d-7e8f-765849305e87",
                ["Item"] = "9c0d1e2f-3a4b-5c6d-7e8f-21039485a332"
            };

            string menuKey;
            if (TypeKeyMap.TryGetValue(type, out menuKey))
            {
                if (!HttpContext.HasAccess(menuKey))
                {
                    return NotFound();
                }
            }
            var departmentId = GetRequiredDepartmentId();
            var applicationDbContext = _context.Purchases
                .Where(c => c.IsActive && c.Type == type && c.DepartmentId == departmentId)
                .Include(p => p.Account)
                .Include(p => p.Party)
                .Include(p => p.PriceType)
                .OrderByDescending(p => p.CreatedDate)
                .Skip(pageIndex * pageSize)
                .Take(pageSize);

            ViewBag.Type = type;
            ViewBag.StartIndex = pageIndex * pageSize;
            return PartialView("_PurchaseTableRows", await applicationDbContext.ToListAsync());
        }

        // GET: Purchase/Details/5 or Purchase/Watch/Details/5 or Purchase/Item/Details/5
        public async Task<IActionResult> Details(int? id, string type = "Watch")
        {
            var TypeKeyMap = new Dictionary<string, string>
            {
                ["Watch"] = "3c4d5e6f-7a8b-9c0d-1e2f-109283749221",
                ["Item"] = "3c4d5e6f-7a8b-9c0d-1e2f-65473829e776"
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
            var purchase = await _context.Purchases
                .Include(p => p.Account)
                .Include(p => p.Party)
                .Include(p => p.PriceType)
                .Include(p => p.Items)
                    .ThenInclude(i => i.Company)
                .Include(p => p.Items)
                    .ThenInclude(i => i.ProductConditionType)
                .Include(p => p.Items)
                    .ThenInclude(i => i.Item)
                .FirstOrDefaultAsync(m => m.Id == id && m.DepartmentId == departmentId);
            if (purchase == null)
            {
                return NotFound();
            }

            ViewBag.Type = type;
            return View(purchase);
        }

        // GET: Purchase/Create or Purchase/Watch/Create or Purchase/Item/Create
        public IActionResult Create(string type = "Watch")
        {
            var TypeKeyMap = new Dictionary<string, string>
            {
                ["Watch"] = "5c6d7e8f-9a0b-1c2d-3e4f-876950416f98",
                ["Item"] = "5c6d7e8f-9a0b-1c2d-3e4f-32140596b443"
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
            var departmentId = GetRequiredDepartmentId();
            var lastSrNo = _context.Purchases
                .Where(p => p.Type == type && p.DepartmentId == departmentId)
                .OrderByDescending(p => p.Id)
                .Select(p => p.SrNo)
                .FirstOrDefault();
            ViewBag.NextSrNo = GenerateNextSrNo(lastSrNo, type);
            ViewBag.Type = type;
            return View(new Purchase());
        }

        // POST: Purchase/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Date,SrNo,PartyId,PaymentType,DueDays,DueDate,AccountId,PriceTypeId,Notes,ExchangeRate,TotalAmount,PayableAmount,AdjustmentAmount,FinalAmount,Type,Id")] Purchase purchase, List<PurchaseItem> items, string type = "Watch")
        {
            var TypeKeyMap = new Dictionary<string, string>
            {
                ["Watch"] = "5c6d7e8f-9a0b-1c2d-3e4f-876950416f98",
                ["Item"] = "5c6d7e8f-9a0b-1c2d-3e4f-32140596b443"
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
                purchase.Items = items;
                ModelState.AddModelError("Items", "At least one item is required.");
            }

            if (ModelState.IsValid)
            {
                var departmentId = GetRequiredDepartmentId();
                // Set purchase type
                purchase.Type = type;
                purchase.DepartmentId = departmentId;

                // Sanitize items based on type
                List<PurchaseItem> validItems;
                if (type == "Item")
                {
                    validItems = (items ?? new List<PurchaseItem>())
                        .Where(i => i.ItemId > 0 && i.Quantity > 0)
                        .ToList();
                }
                else // Watch
                {
                    validItems = (items ?? new List<PurchaseItem>())
                        .Where(i => i.CompanyId > 0 && i.ProductConditionTypeId > 0)
                        .ToList();
                }

                if (validItems.Count == 0)
                {
                    purchase.Items = items;
                    LoadDropdowns();
                    ViewBag.Type = type;
                    ModelState.AddModelError("Items", "At least one item is required.");
                    return View(purchase);
                }

                purchase.Items = validItems;

                foreach (var item in purchase.Items)
                {
                    item.PaymentStatus = "Unpaid";
                }
                purchase.PaymentStatus = "Unpaid";
                _context.Add(purchase);

                // ✅ UPDATE PARTY BALANCE: Only if payment type is Due
                if (purchase.PaymentType == "Due")
                {
                    var party = await _context.Parties.FirstOrDefaultAsync(p => p.Id == purchase.PartyId && p.DepartmentId == departmentId);
                    if (party != null)
                    {
                        // Purchase Due increases what we owe to party, so ADD to balance
                        party.CurrentBalance = (party.CurrentBalance ?? 0) + purchase.FinalAmount;
                    }
                }

                await _context.SaveChangesAsync();

                // ✅ UPDATE ACCOUNT BALANCE: For COD payment type
                if (purchase.PaymentType == "COD" && purchase.AccountId.HasValue)
                {
                    var account = await _context.Accounts.FirstOrDefaultAsync(a => a.Id == purchase.AccountId.Value && a.DepartmentId == departmentId);
                    if (account != null)
                    {
                        // For purchase COD, we're paying out money, so SUBTRACT PayableAmount
                        account.CurrentBalance = (account.CurrentBalance ?? 0) - purchase.PayableAmount;

                        // Create payment entry for COD
                        var payment = new Payment
                        {
                            Date = purchase.Date,
                            PartyId = purchase.PartyId,
                            AccountId = purchase.AccountId ?? 0,
                            Amount = purchase.PayableAmount,
                            ExchangeRate = purchase.ExchangeRate,
                            FinalAmount = purchase.FinalAmount,
                            Type = "Out",
                            Notes = $"COD Payment for Purchase {purchase.SrNo}",
                            IsActive = true,
                            DepartmentId = departmentId
                        };
                        _context.Payments.Add(payment);
                        await _context.SaveChangesAsync();
                        purchase.PaymentId = payment.Id;

                        // Update payment status for all purchase items to 'Paid' for COD
                        foreach (var item in purchase.Items)
                        {
                            item.PaymentStatus = "Paid";
                        }
                        purchase.PaymentStatus = "Paid";
                    }
                }

                // ✅ UPDATE ITEM MASTER STOCK: For Item purchases
                if (type == "Item")
                {
                    foreach (var item in validItems)
                    {
                        if (item.ItemId.HasValue && item.Quantity.HasValue && item.Rate.HasValue)
                        {
                            var itemMaster = await _context.Itemes.FirstOrDefaultAsync(i => i.Id == item.ItemId.Value && i.DepartmentId == departmentId);
                            if (itemMaster != null)
                            {
                                // Calculate new average price using weighted average
                                var oldStock = itemMaster.CurrentStock;
                                var oldAvgPrice = itemMaster.AveragePurchasePrice;
                                var newQty = item.Quantity.Value;
                                var newRate = item.Rate.Value;

                                var totalValue = (oldStock * oldAvgPrice) + (newQty * newRate);
                                var totalQty = oldStock + newQty;

                                itemMaster.CurrentStock = totalQty;
                                itemMaster.AveragePurchasePrice = totalQty > 0 ? totalValue / totalQty : 0;
                            }
                        }
                    }
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index), new { type = type });
            }

            purchase.Items = items;
            LoadDropdowns();
            ViewBag.Type = type;
            return View(purchase);
        }

        // GET: Purchase/Edit/5
        public async Task<IActionResult> Edit(int? id, string type = "Watch")
        {
            var TypeKeyMap = new Dictionary<string, string>
            {
                ["Watch"] = "1c2d3e4f-5a6b-7c8d-9e0f-987061527009",
                ["Item"] = "1c2d3e4f-5a6b-7c8d-9e0f-43251607c554"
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

            var purchase = await _context.Purchases
                .Include(p => p.Items)
                    .ThenInclude(i => i.Item)
                .FirstOrDefaultAsync(p => p.Id == id && p.DepartmentId == GetRequiredDepartmentId());
            if (purchase == null)
            {
                return NotFound();
            }
            LoadDropdowns();
            ViewBag.Type = purchase.Type ?? type;
            return View(purchase);
        }

        // POST: Purchase/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Date,SrNo,PartyId,PaymentType,DueDays,DueDate,AccountId,PriceTypeId,Notes,ExchangeRate,TotalAmount,PayableAmount,AdjustmentAmount,FinalAmount,Type,Id")] Purchase purchase, List<PurchaseItem> items, string type = "Watch")
        {
            var TypeKeyMap = new Dictionary<string, string>
            {
                ["Watch"] = "1c2d3e4f-5a6b-7c8d-9e0f-987061527009",
                ["Item"] = "1c2d3e4f-5a6b-7c8d-9e0f-43251607c554"
            };

            string menuKey;
            if (TypeKeyMap.TryGetValue(type, out menuKey))
            {
                if (!HttpContext.HasAccess(menuKey))
                {
                    return NotFound();
                }
            }
            if (id != purchase.Id)
            {
                return NotFound();
            }

            if (items == null || items.Count == 0)
            {
                purchase.Items = items;
                ModelState.AddModelError("Items", "At least one item is required.");
            }

            if (ModelState.IsValid)
            {
                var departmentId = GetRequiredDepartmentId();
                var existingPurchase = await _context.Purchases
                    .Include(p => p.Items)
                        .ThenInclude(i => i.Item)
                    .FirstOrDefaultAsync(p => p.Id == id && p.DepartmentId == departmentId);

                if (existingPurchase == null) return NotFound();

                var purchaseType = existingPurchase.Type ?? type;

                // ✅ STORE OLD VALUES BEFORE UPDATE
                var oldPartyId = existingPurchase.PartyId;
                var oldFinalAmount = existingPurchase.FinalAmount;
                var oldPayableAmount = existingPurchase.PayableAmount;
                var oldPaymentType = existingPurchase.PaymentType;
                var oldAccountId = existingPurchase.AccountId;

                // Update main purchase fields
                existingPurchase.Date = purchase.Date;
                existingPurchase.SrNo = purchase.SrNo;
                existingPurchase.PartyId = purchase.PartyId;
                existingPurchase.PaymentType = purchase.PaymentType;
                existingPurchase.DueDays = purchase.DueDays;
                existingPurchase.DueDate = purchase.DueDate;
                existingPurchase.AccountId = purchase.AccountId;
                existingPurchase.PriceTypeId = purchase.PriceTypeId;
                existingPurchase.Notes = purchase.Notes;
                existingPurchase.ExchangeRate = purchase.ExchangeRate;
                existingPurchase.PayableAmount = purchase.PayableAmount;
                existingPurchase.AdjustmentAmount = purchase.AdjustmentAmount;
                existingPurchase.FinalAmount = purchase.FinalAmount;
                existingPurchase.TotalAmount = purchase.TotalAmount;

                // Sanitize incoming items based on type
                List<PurchaseItem> validItems;
                if (purchaseType == "Item")
                {
                    validItems = (items ?? new List<PurchaseItem>())
                        .Where(i => i.ItemId > 0 && i.Quantity > 0)
                        .ToList();
                }
                else // Watch
                {
                    validItems = (items ?? new List<PurchaseItem>())
                        .Where(i => i.CompanyId > 0 && i.ProductConditionTypeId > 0)
                        .ToList();
                }

                if (validItems.Count == 0)
                {
                    purchase.Items = items;
                    LoadDropdowns();
                    ViewBag.Type = purchaseType;
                    ModelState.AddModelError("Items", "At least one item is required.");
                    return View(purchase);
                }

                // ✅ REVERT ITEM STOCK FOR DELETED/UPDATED ITEMS (Item type only)
                if (purchaseType == "Item")
                {
                    foreach (var existingItem in existingPurchase.Items)
                    {
                        if (existingItem.ItemId.HasValue && existingItem.Quantity.HasValue && existingItem.Rate.HasValue)
                        {
                            var itemMaster = await _context.Itemes.FirstOrDefaultAsync(i => i.Id == existingItem.ItemId.Value && i.DepartmentId == departmentId);
                            if (itemMaster != null)
                            {
                                // Revert the stock and average price
                                var currentStock = itemMaster.CurrentStock;
                                var currentAvgPrice = itemMaster.AveragePurchasePrice;
                                var removedQty = existingItem.Quantity.Value;
                                var removedRate = existingItem.Rate.Value;

                                var totalValue = (currentStock * currentAvgPrice) - (removedQty * removedRate);
                                var newStock = currentStock - removedQty;

                                itemMaster.CurrentStock = newStock;
                                itemMaster.AveragePurchasePrice = newStock > 0 ? totalValue / newStock : 0;
                            }
                        }
                    }
                }

                // Update items (DELETE, UPDATE, ADD logic)
                var existingItemIds = existingPurchase.Items.Select(i => i.Id).ToList();
                var incomingItemIds = validItems.Where(i => i.Id > 0).Select(i => i.Id).ToList();

                // 1. DELETE
                var itemsToDelete = existingPurchase.Items
                    .Where(ei => !incomingItemIds.Contains(ei.Id))
                    .ToList();
                foreach (var itemToDelete in itemsToDelete)
                {
                    _context.PurchaseItems.Remove(itemToDelete);
                }

                // 2. UPDATE
                var itemsToUpdate = validItems.Where(i => i.Id > 0 && existingItemIds.Contains(i.Id)).ToList();
                foreach (var incomingItem in itemsToUpdate)
                {
                    var existingItem = existingPurchase.Items.FirstOrDefault(ei => ei.Id == incomingItem.Id);
                    if (existingItem != null)
                    {
                        if (purchaseType == "Item")
                        {
                            existingItem.ItemId = incomingItem.ItemId;
                            existingItem.Quantity = incomingItem.Quantity;
                            existingItem.Rate = incomingItem.Rate;
                            existingItem.Price = incomingItem.Price;
                        }
                        else // Watch
                        {
                            existingItem.CompanyId = incomingItem.CompanyId;
                            existingItem.ProductConditionTypeId = incomingItem.ProductConditionTypeId;
                            existingItem.ModelNo = incomingItem.ModelNo;
                            existingItem.SerialNo = incomingItem.SerialNo;
                            existingItem.ReferenceNo = incomingItem.ReferenceNo;
                            existingItem.ManufacturingDate = incomingItem.ManufacturingDate;
                            existingItem.FullSet = incomingItem.FullSet;
                            existingItem.Tag = incomingItem.Tag;
                            existingItem.Box = incomingItem.Box;
                            existingItem.Certificate = incomingItem.Certificate;
                            existingItem.Invoice = incomingItem.Invoice;
                            existingItem.Price = incomingItem.Price;
                        }
                        _context.Entry(existingItem).State = EntityState.Modified;
                    }
                }

                // 3. ADD
                var newItems = validItems.Where(i => i.Id == 0).ToList();
                foreach (var newItem in newItems)
                {
                    newItem.PurchaseId = id;
                    _context.PurchaseItems.Add(newItem);
                }

                if (purchase.PaymentType == "COD")
                {
                    foreach (var item in existingPurchase.Items)
                    {
                        item.PaymentStatus = "Paid";
                    }
                    existingPurchase.PaymentStatus = "Paid";
                }
                else
                {
                    foreach (var item in existingPurchase.Items)
                    {
                        item.PaymentStatus = "Unpaid";
                    }
                    existingPurchase.PaymentStatus = "Unpaid";
                }

                // ✅ REVERT OLD BALANCES
                // Revert old party balance (if was Due)
                if (oldPaymentType == "Due")
                {
                    var oldParty = await _context.Parties.FirstOrDefaultAsync(p => p.Id == oldPartyId && p.DepartmentId == departmentId);
                    if (oldParty != null)
                    {
                        oldParty.CurrentBalance = (oldParty.CurrentBalance ?? 0) - oldFinalAmount;
                    }
                }

                // Revert old account balance (if was COD)
                if (oldPaymentType == "COD" && oldAccountId.HasValue)
                {
                    var oldAccount = await _context.Accounts.FirstOrDefaultAsync(a => a.Id == oldAccountId.Value && a.DepartmentId == departmentId);
                    if (oldAccount != null)
                    {
                        oldAccount.CurrentBalance = (oldAccount.CurrentBalance ?? 0) + oldPayableAmount;
                    }

                    // Remove old payment entry
                    var oldPayment = await _context.Payments
                        .FirstOrDefaultAsync(p => p.Id == existingPurchase.PaymentId && p.DepartmentId == departmentId);
                    if (oldPayment != null)
                    {
                        _context.Payments.Remove(oldPayment);
                    }
                }

                // ✅ APPLY NEW BALANCES
                // Apply new party balance (if is Due)
                if (purchase.PaymentType == "Due")
                {
                    var newParty = await _context.Parties.FirstOrDefaultAsync(p => p.Id == purchase.PartyId && p.DepartmentId == departmentId);
                    if (newParty != null)
                    {
                        newParty.CurrentBalance = (newParty.CurrentBalance ?? 0) + purchase.FinalAmount;
                    }
                }

                // Apply new account balance (if is COD)
                if (purchase.PaymentType == "COD" && purchase.AccountId.HasValue)
                {
                    var newAccount = await _context.Accounts.FirstOrDefaultAsync(a => a.Id == purchase.AccountId.Value && a.DepartmentId == departmentId);
                    if (newAccount != null)
                    {
                        newAccount.CurrentBalance = (newAccount.CurrentBalance ?? 0) - purchase.PayableAmount;

                        // Create new payment entry for COD
                        var payment = new Payment
                        {
                            Date = purchase.Date,
                            PartyId = purchase.PartyId,
                            AccountId = purchase.AccountId ?? 0,
                            Amount = purchase.PayableAmount,
                            ExchangeRate = purchase.ExchangeRate,
                            FinalAmount = purchase.FinalAmount,
                            Type = "Out",
                            Notes = $"COD Payment for Purchase {purchase.SrNo}",
                            IsActive = true,
                            DepartmentId = departmentId
                        };
                        _context.Payments.Add(payment);
                        await _context.SaveChangesAsync();
                        existingPurchase.PaymentId = payment.Id;
                    }
                }

                // ✅ APPLY NEW ITEM STOCK (Item type only)
                if (purchaseType == "Item")
                {
                    foreach (var item in validItems)
                    {
                        if (item.ItemId.HasValue && item.Quantity.HasValue && item.Rate.HasValue)
                        {
                            var itemMaster = await _context.Itemes.FirstOrDefaultAsync(i => i.Id == item.ItemId.Value && i.DepartmentId == departmentId);
                            if (itemMaster != null)
                            {
                                // Add the new stock and recalculate average price
                                var oldStock = itemMaster.CurrentStock;
                                var oldAvgPrice = itemMaster.AveragePurchasePrice;
                                var newQty = item.Quantity.Value;
                                var newRate = item.Rate.Value;

                                var totalValue = (oldStock * oldAvgPrice) + (newQty * newRate);
                                var totalQty = oldStock + newQty;

                                itemMaster.CurrentStock = totalQty;
                                itemMaster.AveragePurchasePrice = totalQty > 0 ? totalValue / totalQty : 0;
                            }
                        }
                    }
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index), new { type = purchaseType });
            }

            purchase.Items = items;
            LoadDropdowns();
            ViewBag.Type = type;
            return View(purchase);
        }

        // GET: Purchase/Delete/5
        public async Task<IActionResult> Delete(int? id, string type = "Watch")
        {
            var TypeKeyMap = new Dictionary<string, string>
            {
                ["Watch"] = "7c8d9e0f-1a2b-3c4d-5e6f-098172638110",
                ["Item"] = "7c8d9e0f-1a2b-3c4d-5e6f-54362718d665"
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

            var purchase = await _context.Purchases
                .Include(p => p.Account)
                .Include(p => p.Party)
                .Include(p => p.PriceType)
                .Include(p => p.Items)
                    .ThenInclude(i => i.Company)
                .Include(p => p.Items)
                    .ThenInclude(i => i.ProductConditionType)
                .Include(p => p.Items)
                    .ThenInclude(i => i.Item)
                .FirstOrDefaultAsync(m => m.Id == id && m.DepartmentId == GetRequiredDepartmentId());
            if (purchase == null)
            {
                return NotFound();
            }

            ViewBag.Type = type;
            return View(purchase);
        }

        // POST: Purchase/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, string type = "Watch")
        {
            var TypeKeyMap = new Dictionary<string, string>
            {
                ["Watch"] = "7c8d9e0f-1a2b-3c4d-5e6f-098172638110",
                ["Item"] = "7c8d9e0f-1a2b-3c4d-5e6f-54362718d665"
            };

            string menuKey;
            if (TypeKeyMap.TryGetValue(type, out menuKey))
            {
                if (!HttpContext.HasAccess(menuKey))
                {
                    return NotFound();
                }
            }
            var departmentId = GetRequiredDepartmentId();
            var purchase = await _context.Purchases
                .Include(p => p.Items)
                .FirstOrDefaultAsync(p => p.Id == id && p.DepartmentId == departmentId);
            if (purchase != null)
            {
                var purchaseType = purchase.Type ?? type;

                // ✅ REVERT PARTY BALANCE: Only if payment type was Due
                if (purchase.PaymentType == "Due")
                {
                    var party = await _context.Parties.FirstOrDefaultAsync(p => p.Id == purchase.PartyId && p.DepartmentId == departmentId);
                    if (party != null)
                    {
                        party.CurrentBalance = (party.CurrentBalance ?? 0) - purchase.FinalAmount;
                    }
                }

                // ✅ REVERT ACCOUNT BALANCE: For COD payment type
                if (purchase.PaymentType == "COD" && purchase.AccountId.HasValue)
                {
                    var account = await _context.Accounts.FirstOrDefaultAsync(a => a.Id == purchase.AccountId.Value && a.DepartmentId == departmentId);
                    if (account != null)
                    {
                        // Add back the PayableAmount to account when deleting purchase
                        account.CurrentBalance = (account.CurrentBalance ?? 0) + purchase.PayableAmount;

                        // Remove payment entry
                        var payment = await _context.Payments
                            .FirstOrDefaultAsync(p => p.Id == purchase.PaymentId && p.DepartmentId == departmentId);
                        if (payment != null)
                        {
                            _context.Payments.Remove(payment);
                        }
                    }
                }

                // ✅ REVERT ITEM STOCK: For Item purchases
                if (purchaseType == "Item")
                {
                    foreach (var item in purchase.Items)
                    {
                        if (item.ItemId.HasValue && item.Quantity.HasValue && item.Rate.HasValue)
                        {
                            var itemMaster = await _context.Itemes.FirstOrDefaultAsync(i => i.Id == item.ItemId.Value && i.DepartmentId == departmentId);
                            if (itemMaster != null)
                            {
                                // Revert the stock and average price
                                var currentStock = itemMaster.CurrentStock;
                                var currentAvgPrice = itemMaster.AveragePurchasePrice;
                                var removedQty = item.Quantity.Value;
                                var removedRate = item.Rate.Value;

                                var totalValue = (currentStock * currentAvgPrice) - (removedQty * removedRate);
                                var newStock = currentStock - removedQty;

                                itemMaster.CurrentStock = newStock;
                                itemMaster.AveragePurchasePrice = newStock > 0 ? totalValue / newStock : 0;
                            }
                        }
                    }
                }

                purchase.IsActive = false;
                purchase.ModifiedDate = DateTimeHelper.GetIndiaStandardTime();
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { type = type });
        }

        private bool PurchaseExists(int id)
        {
            var departmentId = GetRequiredDepartmentId();
            return _context.Purchases.Any(e => e.Id == id && e.DepartmentId == departmentId);
        }

        private void LoadDropdowns()
        {
            var departmentId = GetRequiredDepartmentId();
            var accounts = _context.Accounts
            .Include(a => a.PriceType)
            .Where(a => a.IsActive && a.DepartmentId == departmentId)
            .Select(a => new
            {
                a.Id,
                DisplayText = a.AccountName + " - " + a.PriceType.PriceType
            })
            .ToList();

            ViewData["AccountId"] = new SelectList(accounts, "Id", "DisplayText");
            ViewData["PartyId"] = new SelectList(_context.Parties.Where(c => c.IsActive && c.DepartmentId == departmentId), "Id", "PartyName");
            ViewData["PriceTypeId"] = new SelectList(_context.PriceType.Where(c => c.IsActive && c.DepartmentId == departmentId), "Id", "PriceType");
            ViewBag.Companies = new SelectList(_context.Companies.Where(c => c.IsActive && c.DepartmentId == departmentId), "Id", "CompanyName");
            ViewBag.ProductConditionTypes = new SelectList(_context.ProductConditionTypes.Where(p => p.IsActive && p.DepartmentId == departmentId), "Id", "Name");
            ViewBag.Items = new SelectList(_context.Itemes.Where(i => i.IsActive && i.DepartmentId == departmentId), "Id", "ItemName");
        }

        private string GenerateNextSrNo(string lastSrNo, string type)
        {
            var prefix = type == "Item" ? "PUR-I" : "PUR-W";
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
