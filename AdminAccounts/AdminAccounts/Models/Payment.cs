using AdminAccounts.Helpers;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdminAccounts.Models
{
    public class Payment : BaseEntity
    {
        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTimeHelper.GetIndiaStandardTime();

        [Required]
        [Display(Name = "Party")]
        public int PartyId { get; set; }
        [ValidateNever]
        public PartyMaster Party { get; set; }

        [MaxLength(20)]
        public string? Type { get; set; } // In, Out

        [Required]
        [Display(Name = "Account")]
        public int AccountId { get; set; }
        [ValidateNever]
        public AccountMaster Account { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Amount")]
        [Range(typeof(decimal), "0.01", "999999999999.99", ErrorMessage = "Min value is 0.01")]
        public decimal Amount { get; set; }

        [Column(TypeName = "decimal(18,6)")]
        [Display(Name = "Exchange Rate")]
        [Range(typeof(decimal), "0.000001", "999999999999.999999", ErrorMessage = "Min value is 0.000001")]
        public decimal ExchangeRate { get; set; } = 1;

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Final Amount")]
        public decimal FinalAmount { get; set; }

        [MaxLength(1000)]
        public string? Notes { get; set; }

        // Navigation properties for allocations
        [ValidateNever]
        public ICollection<PaymentAllocation> Allocations { get; set; }

        [Required]
        [Display(Name = "Department")]
        public int DepartmentId { get; set; }
        [ValidateNever]
        public DepartmentMaster Department { get; set; }
    }
}