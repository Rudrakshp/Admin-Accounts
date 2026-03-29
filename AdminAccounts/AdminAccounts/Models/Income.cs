using AdminAccounts.Helpers;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdminAccounts.Models
{
    public class Income : BaseEntity
    {
        [Required, MaxLength(200)]
        [Display(Name = "Income Source")]
        public string IncomeSource { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTimeHelper.GetIndiaStandardTime();

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Amount")]
        [Range(typeof(decimal), "0.01", "999999999999.99", ErrorMessage = "Min value is 0.01")]
        public decimal Amount { get; set; }

        [Required]
        [Display(Name = "Account")]
        public int AccountId { get; set; }
        
        [ValidateNever]
        public AccountMaster Account { get; set; }

        [MaxLength(1000)]
        public string? Notes { get; set; }

        [Required]
        [Display(Name = "Department")]
        public int DepartmentId { get; set; }
        [ValidateNever]
        public DepartmentMaster Department { get; set; }
    }
}
