using AdminAccounts.Helpers;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace AdminAccounts.Models
{
    public class Sale : BaseEntity
    {
        [MaxLength(50)]
        public string? Type {  get; set; }

        // Common fields for both Watch and Item
        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTimeHelper.GetIndiaStandardTime();

        [Required, MaxLength(50)]
        [Display(Name = "SR No")]
        public string SrNo { get; set; }

        [Required]
        [Display(Name = "Party")]
        public int PartyId { get; set; }
        [ValidateNever]
        public PartyMaster Party { get; set; }

        [MaxLength(20)]
        [Display(Name = "Payment Type")]
        public string PaymentType { get; set; } // COD, Due

        [Display(Name = "Due Days")]
        public int? DueDays { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Due Date")]
        public DateTime? DueDate { get; set; } = DateTimeHelper.GetIndiaStandardTime();

        [Display(Name = "Account")]
        public int? AccountId { get; set; }
        [ValidateNever]
        public AccountMaster Account { get; set; }

        [MaxLength(1000)]
        [Display(Name = "Notes")]
        public string? Notes { get; set; }

        [Display(Name = "Price Type")]
        public int? PriceTypeId { get; set; }
        [ValidateNever]
        public PriceTypeMaster PriceType { get; set; }

        [Column(TypeName = "decimal(18,6)")]
        [Display(Name = "Exchange Rate")]
        [Range(typeof(decimal), "0.000001", "999999999999.999999", ErrorMessage = "Min value is 0.000001")]
        public decimal ExchangeRate { get; set; } = 1;

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Total Amount")]
        public decimal TotalAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Payable Amount")]
        public decimal PayableAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Adjustment Amount")]
        public decimal? AdjustmentAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Final Amount")]
        public decimal FinalAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Received Amount")]
        public decimal? ReceivedAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Pending Amount")]
        public decimal? PendingAmount { get; set; }

        [Display(Name = "Payment Id")]
        public int? PaymentId { get; set; }
        [ValidateNever]
        public Payment Payment { get; set; }

        [MaxLength(100)]
        [Display(Name = "Payment Status")]
        public string? PaymentStatus { get; set; }

        [ValidateNever]
        public ICollection<SaleItem> Items { get; set; }

        [Required]
        [Display(Name = "Department")]
        public int DepartmentId { get; set; }
        [ValidateNever]
        public DepartmentMaster Department { get; set; }
    }
}
