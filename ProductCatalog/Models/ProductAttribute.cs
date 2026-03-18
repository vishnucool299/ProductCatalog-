using System.ComponentModel.DataAnnotations;

namespace ProductCatalog.Models
{
    public class ProductAttribute
    {
        [Key]
        public int AttributeId { get; set; } // Primary key for the ProductAttribute entity

        public int ProductId { get; set; } // Foreign key to the Product entity

        public string AttributeName { get; set; } = string.Empty; // The name of the attribute, e.g., "Color", "Size", "Material", etc.

        public string AttributeValue { get; set; } = string.Empty; // The value of the attribute, e.g., "Red", "Large", "Cotton", etc.

        public Product? Product { get; set; } // Navigation property to the related Product
    }
}
