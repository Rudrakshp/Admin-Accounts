using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace AdminAccounts.Models
{
    public class CompanyMaster : BaseEntity
    {
        [Required, MaxLength(200)]
        [Display(Name = "Company Name")]
        public string CompanyName { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required]
        [Display(Name = "Department")]
        public int DepartmentId { get; set; }
        [ValidateNever]
        public DepartmentMaster Department { get; set; }
    }
}
