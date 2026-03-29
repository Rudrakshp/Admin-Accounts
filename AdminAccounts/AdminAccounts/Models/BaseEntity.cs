using System.ComponentModel.DataAnnotations;
using AdminAccounts.Helpers;
using AdminAccounts.Models;
namespace AdminAccounts.Models
{
    public abstract class BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Created Date")]
        public DateTime? CreatedDate { get; set; } = DateTimeHelper.GetIndiaStandardTime();

        [Display(Name = "Created By")]
        public string? CreatedBy { get; set; }

        [Display(Name = "Modified Date")]
        public DateTime? ModifiedDate { get; set; } = DateTimeHelper.GetIndiaStandardTime();

        [Display(Name = "Modified By")]
        public string? ModifiedBy { get; set; }

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; } = true;
    }
}
