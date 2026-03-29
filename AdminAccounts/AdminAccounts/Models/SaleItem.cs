using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.Text.Json.Serialization;

namespace AdminAccounts.Models
{
    public class SaleItem : BaseEntity
    {
        [Required]
        [Display(Name = "Sale")]
        public int SaleId { get; set; }
        [ValidateNever]
        [JsonIgnore]
        public Sale Sale { get; set; }

        // For Watch sales
        [Display(Name = "Purchase Item")]
        public int? PurchaseItemId { get; set; }
        [ValidateNever]
        [JsonIgnore]
        public PurchaseItem? PurchaseItem { get; set; }

        // For Item sales
        [Display(Name = "Item")]
        public int? ItemId { get; set; }
        [ValidateNever]
        [JsonIgnore]
        public ItemMaster? Item { get; set; }

        [Display(Name = "Quantity")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Quantity must be greater than 0")]
        [Column(TypeName = "decimal(18,3)")]
        public decimal? Quantity { get; set; }

        [Display(Name = "Rate")]
        [Column(TypeName = "decimal(18,9)")]
        [Range(0.000000001, double.MaxValue, ErrorMessage = "Rate must be greater than 0")]
        public decimal? Rate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Price")]
        public decimal Price { get; set; }

        [MaxLength(100)]
        [Display(Name = "Payment Status")]
        public string? PaymentStatus { get; set; }
    }
}
