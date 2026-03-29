using System.ComponentModel.DataAnnotations;

namespace AdminAccounts.Models
{
    public class DepartmentMaster : BaseEntity
    {
        [Required, MaxLength(200)]
        [Display(Name = "Department Name")]
        public string DepartmentName { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }
    }
}
