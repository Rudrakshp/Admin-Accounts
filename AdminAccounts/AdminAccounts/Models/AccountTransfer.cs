using AdminAccounts.Helpers;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdminAccounts.Models
{
    public class AccountTransfer : BaseEntity
    {
        [Required]
        [Display(Name = "From Account")]
        public int FromAccountId { get; set; }
        [ValidateNever]
        public AccountMaster FromAccount { get; set; }

        [Required]
        [Display(Name = "To Account")]
        public int ToAccountId { get; set; }
        [ValidateNever]
        public AccountMaster ToAccount { get; set; }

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

        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTimeHelper.GetIndiaStandardTime();

        [MaxLength(1000)]
        public string? Notes { get; set; }

        [Required]
        [Display(Name = "Department")]
        public int DepartmentId { get; set; }
        [ValidateNever]
        public DepartmentMaster Department { get; set; }
    }
}
