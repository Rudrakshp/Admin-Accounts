using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdminAccounts.Models
{
    public class ItemMaster : BaseEntity
    {
        [Required, MaxLength(200)]
        [Display(Name = "Item Name")]
        public string ItemName { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        [Display(Name = "Current Stock")]
        [Column(TypeName = "decimal(18,3)")]
        public decimal CurrentStock { get; set; } = 0;

        [Display(Name = "Average Purchase Price")]
        [Column(TypeName = "decimal(18,9)")]
        public decimal AveragePurchasePrice { get; set; } = 0;

        [Display(Name = "Selling Price")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal SellingPrice { get; set; } = 0;

        [Display(Name = "Minimum Stock Level")]
        [Column(TypeName = "decimal(18,3)")]
        public decimal MinimumStockLevel { get; set; } = 0;

        [Required]
        [Display(Name = "Department")]
        public int DepartmentId { get; set; }
        [ValidateNever]
        public DepartmentMaster Department { get; set; }
    }
}
