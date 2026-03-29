using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdminAccounts.Models
{
    public class AccountMaster : BaseEntity
    {
        [Required, MaxLength(200)]
        [Display(Name = "Account Name")]
        public string AccountName { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required]
        [Display(Name = "Price Type")]
        public int PriceTypeId { get; set; }
        [ValidateNever]
        public PriceTypeMaster PriceType { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Opening Balance")]
        public decimal OpeningBalance { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Current Balance")]
        public decimal? CurrentBalance { get; set; }

        [Required]
        [Display(Name = "Department")]
        public int DepartmentId { get; set; }
        [ValidateNever]
        public DepartmentMaster Department { get; set; }
    }
}
