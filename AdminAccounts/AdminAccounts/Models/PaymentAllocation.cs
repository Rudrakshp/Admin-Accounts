using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace AdminAccounts.Models
{
    /// <summary>
    /// Tracks how payments are allocated to purchases and sales
    /// This allows one payment to be split across multiple invoices
    /// </summary>
    public class PaymentAllocation : BaseEntity
    {
        [Required]
        [Display(Name = "Payment")]
        public int PaymentId { get; set; }
        [ValidateNever]
        public Payment Payment { get; set; }

        // Only one of these should be set - either Purchase OR Sale
        [Display(Name = "Purchase")]
        public int? PurchaseId { get; set; }
        [ValidateNever]
        public Purchase Purchase { get; set; }

        [Display(Name = "Sale")]
        public int? SaleId { get; set; }
        [ValidateNever]
        public Sale Sale { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Allocated Amount")]
        public decimal AllocatedAmount { get; set; }

        [MaxLength(500)]
        public string Notes { get; set; }

        // Tracks the allocation sequence
        [Display(Name = "Allocation Order")]
        public int AllocationOrder { get; set; }
    }
}