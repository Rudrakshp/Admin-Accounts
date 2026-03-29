using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.Text.Json.Serialization;

namespace AdminAccounts.Models
{
    public class PurchaseItem : BaseEntity
    {
        [Required]
        [Display(Name = "Purchase")]
        public int PurchaseId { get; set; }
        [ValidateNever]
        [JsonIgnore]
        public Purchase Purchase { get; set; }

        // Watch specific fields
        [Display(Name = "Company")]
        public int? CompanyId { get; set; }
        [ValidateNever]
        [JsonIgnore]
        public CompanyMaster? Company { get; set; }

        [Display(Name = "Product Condition Type")]
        public int? ProductConditionTypeId { get; set; }
        [ValidateNever]
        [JsonIgnore]
        public ProductConditionType? ProductConditionType { get; set; }

        [MaxLength(100)]
        [Display(Name = "Model No")]
        public string? ModelNo { get; set; }

        [MaxLength(100)]
        [Display(Name = "Serial No")]
        public string? SerialNo { get; set; }

        [MaxLength(100)]
        [Display(Name = "Reference No")]
        public string? ReferenceNo { get; set; }

        [MaxLength(7)] // MM/YYYY
        [Display(Name = "Manufacturing Date")]
        public string? ManufacturingDate { get; set; }

        [Display(Name = "Full Set")]
        public bool FullSet { get; set; }
        [Display(Name = "Tag")]
        public bool Tag { get; set; }
        [Display(Name = "Box")]
        public bool Box { get; set; }
        [Display(Name = "Certificate")]
        public bool Certificate { get; set; }
        [Display(Name = "Invoice")]
        public bool Invoice { get; set; }

        // Item specific fields
        [Display(Name = "Item")]
        public int? ItemId { get; set; }
        [ValidateNever]
        [JsonIgnore]
        public ItemMaster? Item { get; set; }

        [Display(Name = "Quantity")]
        [Range(0.001, double.MaxValue, ErrorMessage = "Quantity must be greater than 0")]
        [Column(TypeName = "decimal(18,3)")]
        public decimal? Quantity { get; set; }

        [Display(Name = "Rate")]
        [Column(TypeName = "decimal(18,9)")]
        [Range(0.000000001, double.MaxValue, ErrorMessage = "Rate must be greater than 0")]
        public decimal? Rate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Price")]
        public decimal Price { get; set; }


        [Display(Name = "Is Sold")]
        public bool IsSold { get; set; } = false;

        [MaxLength(100)]
        [Display(Name = "Payment Status")]
        public string? PaymentStatus { get; set; }
    }
}
