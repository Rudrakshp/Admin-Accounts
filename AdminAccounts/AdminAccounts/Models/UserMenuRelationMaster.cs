using AdminAccounts.Migrations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace AdminAccounts.Models
{
    public class UserMenuRelationMaster : BaseEntity
    {
        [Display(Name = "User")]
        public int User_ID { get; set; }
        [ValidateNever]
        public User? User { get; set; }

        [Display(Name = "User")]
        public int Menu_ID { get; set; }
        [ValidateNever]
        public MenuMaster? Menu { get; set; }
    }
}
