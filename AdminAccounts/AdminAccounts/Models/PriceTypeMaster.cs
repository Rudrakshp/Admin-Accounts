using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace AdminAccounts.Models
{
    public class PriceTypeMaster : BaseEntity
    {
        [Required, MaxLength(10)]
        [Display(Name = "Price Type")]
        public string PriceType { get; set; }

        [Required]
        [Display(Name = "Department")]
        public int DepartmentId { get; set; }
        [ValidateNever]
        public DepartmentMaster Department { get; set; }
    }
}
