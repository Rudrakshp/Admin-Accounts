using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace AdminAccounts.Models
{

    public class User : BaseEntity
    {
        [Required, MaxLength(100)]
        [Display(Name = "Username")]
        public string Username { get; set; }

        [Required, MaxLength(255)]
        [Display(Name = "Password")]
        public string Password{ get; set; }

        [Required, MaxLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required]
        [Display(Name = "Department")]
        public int DepartmentId { get; set; }
        [ValidateNever]
        public DepartmentMaster Department { get; set; }

        [MaxLength(100)]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [MaxLength(20)]
        [Display(Name = "Role")]
        public string Role { get; set; } = "User"; // Admin, User
    }
}
