using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdminAccounts.Models
{
    public class PartyMaster : BaseEntity
    {
        [Required, MaxLength(200)]
        [Display(Name = "Party Name")]
        public string PartyName { get; set; }

        [MaxLength(500)]
        public string? Address { get; set; }

        [MaxLength(10)]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Contact must be exactly 10 digits.")]
        public string? Contact { get; set; }

        [MaxLength(100)]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string? Email { get; set; }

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