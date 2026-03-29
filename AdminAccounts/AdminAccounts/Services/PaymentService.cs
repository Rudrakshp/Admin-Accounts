using AdminAccounts.Data;
using AdminAccounts.Helpers;
using AdminAccounts.Models;
using Microsoft.EntityFrameworkCore;

namespace AdminAccounts.Services
{
    public interface IPaymentService
    {
        Task ProcessPaymentInAsync(Payment payment);
        Task ProcessPaymentOutAsync(Payment payment);
        Task ReversePaymentInAsync(Payment payment);
        Task ReversePaymentOutAsync(Payment payment);
    }

    public class PaymentService : IPaymentService
    {
        private readonly ApplicationDbContext _context;

        public PaymentService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Process Payment IN - Allocate to Sales
        /// </summary>
        public async Task ProcessPaymentInAsync(Payment payment)
        {
            // 1. Update Account Balance (ADD amount)
            var account = await _context.Accounts.FindAsync(payment.AccountId);
            if (account != null)
            {
                account.CurrentBalance = (account.CurrentBalance ?? 0) + payment.Amount;
            }

            // 2. Update Party Balance (ADD FinalAmount - party owes us less)
            var party = await _context.Parties.FindAsync(payment.PartyId);
            if (party != null)
            {
                party.CurrentBalance = (party.CurrentBalance ?? 0) + payment.FinalAmount;
            }

            // 3. Allocate to Sales (oldest first, unpaid/partial)
            await AllocateToSalesAsync(payment);

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Process Payment OUT - Allocate to Purchases
        /// </summary>
        public async Task ProcessPaymentOutAsync(Payment payment)
        {
            // 1. Update Account Balance (SUBTRACT amount)
            var account = await _context.Accounts.FindAsync(payment.AccountId);
            if (account != null)
            {
                account.CurrentBalance = (account.CurrentBalance ?? 0) - payment.Amount;
            }

            // 2. Update Party Balance (SUBTRACT FinalAmount - we owe party less)
            var party = await _context.Parties.FindAsync(payment.PartyId);
            if (party != null)
            {
                party.CurrentBalance = (party.CurrentBalance ?? 0) - payment.FinalAmount;
            }

            // 3. Allocate to Purchases (oldest first, unpaid/partial)
            await AllocateToPurchasesAsync(payment);

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Reverse Payment IN - When deleting/editing
        /// </summary>
        public async Task ReversePaymentInAsync(Payment payment)
        {
            // 1. Revert Account Balance
            var oldAccount = await _context.Accounts.FindAsync(payment.AccountId);
            if (oldAccount != null)
            {
                oldAccount.CurrentBalance = (oldAccount.CurrentBalance ?? 0) - payment.Amount;
            }

            // 2. Revert Party Balance
            var oldParty = await _context.Parties.FindAsync(payment.PartyId);
            if (oldParty != null)
            {
                oldParty.CurrentBalance = (oldParty.CurrentBalance ?? 0) - payment.FinalAmount;
            }

            // 3. Reverse allocation from Sales
            await ReverseAllocationFromSalesAsync(payment);

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Reverse Payment OUT - When deleting/editing
        /// </summary>
        public async Task ReversePaymentOutAsync(Payment payment)
        {
            // 1. Revert Account Balance
            var oldAccount = await _context.Accounts.FindAsync(payment.AccountId);
            if (oldAccount != null)
            {
                oldAccount.CurrentBalance = (oldAccount.CurrentBalance ?? 0) + payment.Amount;
            }

            // 2. Revert Party Balance
            var oldParty = await _context.Parties.FindAsync(payment.PartyId);
            if (oldParty != null)
            {
                oldParty.CurrentBalance = (oldParty.CurrentBalance ?? 0) + payment.FinalAmount;
            }

            // 3. Reverse allocation from Purchases
            await ReverseAllocationFromPurchasesAsync(payment);

            await _context.SaveChangesAsync();
        }

        #region Private Helper Methods

        private async Task AllocateToSalesAsync(Payment payment)
        {
            // Get unpaid/partial sales for this party (oldest first)
            var sales = await _context.Sales
                .Where(s => s.PartyId == payment.PartyId &&
                           s.IsActive &&
                           (s.PaymentStatus == "Unpaid" || s.PaymentStatus == "Partial"))
                .OrderBy(s => s.Date)
                .ThenBy(s => s.Id)
                .ToListAsync();

            decimal remainingAmount = payment.FinalAmount;
            int allocationOrder = 1;

            foreach (var sale in sales)
            {
                if (remainingAmount <= 0) break;

                decimal pendingAmount = sale.FinalAmount - (sale.ReceivedAmount ?? 0);
                decimal amountToApply = Math.Min(remainingAmount, pendingAmount);

                // Create allocation record
                var allocation = new PaymentAllocation
                {
                    PaymentId = payment.Id,
                    SaleId = sale.Id,
                    AllocatedAmount = amountToApply,
                    AllocationOrder = allocationOrder++,
                    Notes = $"Auto-allocated to Sale {sale.SrNo}"
                };
                _context.PaymentAllocations.Add(allocation);

                // Update sale
                sale.ReceivedAmount = (sale.ReceivedAmount ?? 0) + amountToApply;
                sale.PendingAmount = sale.FinalAmount - sale.ReceivedAmount;

                // Update payment status
                if (sale.ReceivedAmount >= sale.FinalAmount)
                {
                    sale.PaymentStatus = "Paid";
                    sale.PendingAmount = 0;
                }
                else if (sale.ReceivedAmount > 0)
                {
                    sale.PaymentStatus = "Partial";
                }

                remainingAmount -= amountToApply;
            }
        }

        private async Task AllocateToPurchasesAsync(Payment payment)
        {
            // Get unpaid/partial purchases for this party (oldest first)
            var purchases = await _context.Purchases
                .Where(p => p.PartyId == payment.PartyId &&
                           p.IsActive &&
                           (p.PaymentStatus == "Unpaid" || p.PaymentStatus == "Partial"))
                .OrderBy(p => p.Date)
                .ThenBy(p => p.Id)
                .ToListAsync();

            decimal remainingAmount = payment.FinalAmount;
            int allocationOrder = 1;

            foreach (var purchase in purchases)
            {
                if (remainingAmount <= 0) break;

                decimal pendingAmount = purchase.FinalAmount - (purchase.PaidAmount ?? 0);
                decimal amountToApply = Math.Min(remainingAmount, pendingAmount);

                // Create allocation record
                var allocation = new PaymentAllocation
                {
                    PaymentId = payment.Id,
                    PurchaseId = purchase.Id,
                    AllocatedAmount = amountToApply,
                    AllocationOrder = allocationOrder++,
                    Notes = $"Auto-allocated to Purchase {purchase.SrNo}"
                };
                _context.PaymentAllocations.Add(allocation);

                // Update purchase
                purchase.PaidAmount = (purchase.PaidAmount ?? 0) + amountToApply;
                purchase.PendingAmount = purchase.FinalAmount - purchase.PaidAmount;

                // Update payment status
                if (purchase.PaidAmount >= purchase.FinalAmount)
                {
                    purchase.PaymentStatus = "Paid";
                    purchase.PendingAmount = 0;
                }
                else if (purchase.PaidAmount > 0)
                {
                    purchase.PaymentStatus = "Partial";
                }

                remainingAmount -= amountToApply;
            }
        }

        private async Task ReverseAllocationFromSalesAsync(Payment payment)
        {
            // Get all allocations for this payment
            var allocations = await _context.PaymentAllocations
                .Where(pa => pa.PaymentId == payment.Id && pa.SaleId != null)
                .Include(pa => pa.Sale)
                .OrderByDescending(pa => pa.AllocationOrder) // Reverse in LIFO order
                .ToListAsync();

            foreach (var allocation in allocations)
            {
                var sale = allocation.Sale;
                if (sale != null)
                {
                    // Reverse the allocation
                    sale.ReceivedAmount = (sale.ReceivedAmount ?? 0) - allocation.AllocatedAmount;
                    sale.PendingAmount = sale.FinalAmount - sale.ReceivedAmount;

                    // Update payment status
                    if (sale.ReceivedAmount <= 0)
                    {
                        sale.PaymentStatus = "Unpaid";
                        sale.ReceivedAmount = 0;
                    }
                    else if (sale.ReceivedAmount < sale.FinalAmount)
                    {
                        sale.PaymentStatus = "Partial";
                    }
                    else
                    {
                        sale.PaymentStatus = "Paid";
                    }
                }

                // Remove the allocation record
                _context.PaymentAllocations.Remove(allocation);
            }
        }

        private async Task ReverseAllocationFromPurchasesAsync(Payment payment)
        {
            // Get all allocations for this payment
            var allocations = await _context.PaymentAllocations
                .Where(pa => pa.PaymentId == payment.Id && pa.PurchaseId != null)
                .Include(pa => pa.Purchase)
                .OrderByDescending(pa => pa.AllocationOrder) // Reverse in LIFO order
                .ToListAsync();

            foreach (var allocation in allocations)
            {
                var purchase = allocation.Purchase;
                if (purchase != null)
                {
                    // Reverse the allocation
                    purchase.PaidAmount = (purchase.PaidAmount ?? 0) - allocation.AllocatedAmount;
                    purchase.PendingAmount = purchase.FinalAmount - purchase.PaidAmount;

                    // Update payment status
                    if (purchase.PaidAmount <= 0)
                    {
                        purchase.PaymentStatus = "Unpaid";
                        purchase.PaidAmount = 0;
                    }
                    else if (purchase.PaidAmount < purchase.FinalAmount)
                    {
                        purchase.PaymentStatus = "Partial";
                    }
                    else
                    {
                        purchase.PaymentStatus = "Paid";
                    }
                }

                // Remove the allocation record
                _context.PaymentAllocations.Remove(allocation);
            }
        }

        #endregion
    }
}