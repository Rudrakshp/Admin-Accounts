using AdminAccounts.Attribute;
using AdminAccounts.Data;
using AdminAccounts.Helpers;
using AdminAccounts.Models;
using AdminAccounts.Services;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AdminAccounts.Controllers
{
    [SessionAuthorize]
    public class PaymentController : BaseController
    {
        private readonly ApplicationDbContext _context;
        private readonly IPaymentService _paymentService;

        public PaymentController(ApplicationDbContext context, IPaymentService paymentService)
        {
            _context = context;
            _paymentService = paymentService;
        }

        // GET: Payment
        public async Task<IActionResult> Index(string PaymentType)
        {
            var TypeKeyMap = new Dictionary<string, string>
            {
                ["In"] = "9c0d1e2f-3a4b-5c6d-7e8f-76584930a287",
                ["Out"] = "9c0d1e2f-3a4b-5c6d-7e8f-21039485f732"
            };

            string menuKey;
            if (TypeKeyMap.TryGetValue(PaymentType, out menuKey))
            {
                if (!HttpContext.HasAccess(menuKey))
                {
                    return NotFound();
                }
            }
            else
            {
                return NotFound();
            }
            ViewBag.PaymentType = PaymentType;
            if (PaymentType == "In")
            {
                var applicationDbContext = _context.Payments
                    .Where(c => c.IsActive && c.Type == "In" && c.DepartmentId == GetRequiredDepartmentId())
                    .Include(p => p.Account)
                    .Include(p => p.Party)
                    .OrderByDescending(p => p.CreatedDate);
                return View(await applicationDbContext.ToListAsync());
            }
            else if (PaymentType == "Out")
            {
                var applicationDbContext = _context.Payments
                    .Where(c => c.IsActive && c.Type == "Out" && c.DepartmentId == GetRequiredDepartmentId())
                    .Include(p => p.Account)
                    .Include(p => p.Party)
                    .OrderByDescending(p => p.CreatedDate);
                return View(await applicationDbContext.ToListAsync());
            }
            return NotFound();
        }

        // GET: Payment/Details/5
        public async Task<IActionResult> Details(int? id, string PaymentType)
        {
            var TypeKeyMap = new Dictionary<string, string>
            {
                ["In"] = "3c4d5e6f-7a8b-9c0d-1e2f-10928374e621",
                ["Out"] = "3c4d5e6f-7a8b-9c0d-1e2f-654738293b76"
            };

            string menuKey;
            if (TypeKeyMap.TryGetValue(PaymentType, out menuKey))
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

            var payment = await _context.Payments
                .Include(p => p.Account)
                .Include(p => p.Party)
                .Include(p => p.Allocations)
                    .ThenInclude(a => a.Sale)
                .Include(p => p.Allocations)
                    .ThenInclude(a => a.Purchase)
                .FirstOrDefaultAsync(m => m.Id == id && m.DepartmentId == GetRequiredDepartmentId());
            if (payment == null)
            {
                return NotFound();
            }

            return View(payment);
        }

        // GET: Payment/Create
        public IActionResult Create(string PaymentType)
        {
            var TypeKeyMap = new Dictionary<string, string>
            {
                ["In"] = "5c6d7e8f-9a0b-1c2d-3e4f-87695041b398",
                ["Out"] = "5c6d7e8f-9a0b-1c2d-3e4f-321405960843"
            };

            string menuKey;
            if (TypeKeyMap.TryGetValue(PaymentType, out menuKey))
            {
                if (!HttpContext.HasAccess(menuKey))
                {
                    return NotFound();
                }
            }
            if (PaymentType != "In" && PaymentType != "Out")
            {
                return NotFound();
            }
            ViewBag.PaymentType = PaymentType;
            LoadDropdowns();
            var model = new Payment
            {
                Type = PaymentType,
                ExchangeRate = 1
            };
            return View(model);
        }

        // POST: Payment/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Date,PartyId,Amount,ExchangeRate,FinalAmount,AccountId,Notes,Type,Id")] Payment payment)
        {
            var TypeKeyMap = new Dictionary<string, string>
            {
                ["In"] = "5c6d7e8f-9a0b-1c2d-3e4f-87695041b398",
                ["Out"] = "5c6d7e8f-9a0b-1c2d-3e4f-321405960843"
            };

            string menuKey;
            if (TypeKeyMap.TryGetValue(payment.Type, out menuKey))
            {
                if (!HttpContext.HasAccess(menuKey))
                {
                    return NotFound();
                }
            }
            if (ModelState.IsValid)
            {
                // Calculate FinalAmount if not set
                if (payment.FinalAmount == 0)
                {
                    payment.FinalAmount = payment.Amount * payment.ExchangeRate;
                }

                // Add payment to database first
                payment.DepartmentId = GetRequiredDepartmentId();
                _context.Add(payment);
                await _context.SaveChangesAsync();

                // UPDATE BALANCES based on payment type
                if (payment.Type == "In")
                {

                    // Process payment allocation
                    await _paymentService.ProcessPaymentInAsync(payment);
                }
                else if (payment.Type == "Out")
                {

                    // Process payment allocation
                    await _paymentService.ProcessPaymentOutAsync(payment);
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index), new { PaymentType = payment.Type });
            }

            LoadDropdowns();
            return View(payment);
        }

        // GET: Payment/Edit/5
        public async Task<IActionResult> Edit(int? id, string PaymentType)
        {
            var TypeKeyMap = new Dictionary<string, string>
            {
                ["In"] = "1c2d3e4f-5a6b-7c8d-9e0f-98706152c409",
                ["Out"] = "1c2d3e4f-5a6b-7c8d-9e0f-432516071954"
            };

            string menuKey;
            if (TypeKeyMap.TryGetValue(PaymentType, out menuKey))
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
            var payment = await _context.Payments.FirstOrDefaultAsync(p => p.Id == id && p.DepartmentId == departmentId);
            if (payment == null)
            {
                return NotFound();
            }
            LoadDropdowns();
            return View(payment);
        }

        // POST: Payment/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Date,PartyId,Type,Amount,ExchangeRate,FinalAmount,AccountId,Notes,Id")] Payment payment)
        {
            var TypeKeyMap = new Dictionary<string, string>
            {
                ["In"] = "1c2d3e4f-5a6b-7c8d-9e0f-98706152c409",
                ["Out"] = "1c2d3e4f-5a6b-7c8d-9e0f-432516071954"
            };

            string menuKey;
            if (TypeKeyMap.TryGetValue(payment.Type, out menuKey))
            {
                if (!HttpContext.HasAccess(menuKey))
                {
                    return NotFound();
                }
            }
            if (id != payment.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var existingPayment = await _context.Payments.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id && p.DepartmentId == GetRequiredDepartmentId());
                if (existingPayment == null) return NotFound();

                // ✅ REVERT OLD BALANCES
                if (existingPayment.Type == "In")
                {
                    // Reverse allocation
                    await _paymentService.ReversePaymentInAsync(existingPayment);
                }
                else if (existingPayment.Type == "Out")
                {
                    // Reverse allocation
                    await _paymentService.ReversePaymentOutAsync(existingPayment);
                }

                // Update payment
                var paymentToUpdate = await _context.Payments.FirstOrDefaultAsync(p => p.Id == id && p.DepartmentId == GetRequiredDepartmentId());
                paymentToUpdate.Date = payment.Date;
                paymentToUpdate.PartyId = payment.PartyId;
                paymentToUpdate.Type = payment.Type;
                paymentToUpdate.Amount = payment.Amount;
                paymentToUpdate.ExchangeRate = payment.ExchangeRate;
                paymentToUpdate.FinalAmount = payment.FinalAmount;
                paymentToUpdate.AccountId = payment.AccountId;
                paymentToUpdate.Notes = payment.Notes;

                await _context.SaveChangesAsync();

                // ✅ APPLY NEW BALANCES
                if (payment.Type == "In")
                {
                    // Apply new allocation
                    await _paymentService.ProcessPaymentInAsync(paymentToUpdate);
                }
                else if (payment.Type == "Out")
                {
                    // Apply new allocation
                    await _paymentService.ProcessPaymentOutAsync(paymentToUpdate);
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index), new { PaymentType = payment.Type });
            }

            LoadDropdowns();
            return View(payment);
        }

        // GET: Payment/Delete/5
        public async Task<IActionResult> Delete(int? id, string PaymentType)
        {
            var TypeKeyMap = new Dictionary<string, string>
            {
                ["In"] = "7c8d9e0f-1a2b-3c4d-5e6f-09817263d510",
                ["Out"] = "7c8d9e0f-1a2b-3c4d-5e6f-543627182a65"
            };

            string menuKey;
            if (TypeKeyMap.TryGetValue(PaymentType, out menuKey))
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

            var payment = await _context.Payments
                .Include(p => p.Account)
                .Include(p => p.Party)
                .Include(p => p.Allocations)
                    .ThenInclude(a => a.Sale)
                .Include(p => p.Allocations)
                    .ThenInclude(a => a.Purchase)
                .FirstOrDefaultAsync(m => m.Id == id && m.DepartmentId == GetRequiredDepartmentId());
            if (payment == null)
            {
                return NotFound();
            }

            return View(payment);
        }

        // POST: Payment/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, string PaymentType)
        {
            var departmentId = GetRequiredDepartmentId();
            var payment = await _context.Payments.FirstOrDefaultAsync(p => p.Id == id && p.DepartmentId == departmentId);
            if (payment != null)
            {
                PaymentType = payment.Type;
                var TypeKeyMap = new Dictionary<string, string>
                {
                    ["In"] = "7c8d9e0f-1a2b-3c4d-5e6f-09817263d510",
                    ["Out"] = "7c8d9e0f-1a2b-3c4d-5e6f-543627182a65"
                };

                string menuKey;
                if (TypeKeyMap.TryGetValue(PaymentType, out menuKey))
                {
                    if (!HttpContext.HasAccess(menuKey))
                    {
                        return NotFound();
                    }
                }
                // ✅ REVERT BALANCES
                if (payment.Type == "In")
                {
                    // Reverse payment allocation
                    await _paymentService.ReversePaymentInAsync(payment);
                }
                else if (payment.Type == "Out")
                {
                    // Reverse payment allocation
                    await _paymentService.ReversePaymentOutAsync(payment);
                }

                _context.Payments.Remove(payment);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index), new { PaymentType = payment?.Type ?? "In" });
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
        }

        private bool PaymentExists(int id)
        {
            var departmentId = GetRequiredDepartmentId();
            return _context.Payments.Any(e => e.Id == id && e.DepartmentId == departmentId);
        }
    }
}