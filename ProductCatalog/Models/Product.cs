using Microsoft.AspNetCore.Mvc;

namespace ProductCatalog.Models
{
    public class Product
    {
        public int ProductId { get; set; } // Primary key for the Product entity

        public string ProductName { get; set; } = string.Empty; // The name of the product

        public decimal PricePerItem { get; set; }// The price of a single item of the product

        public double AverageCustomerRating { get; set; }// The average customer rating for the product, typically on a scale of 1 to 5

        public ICollection<ProductAttribute> Attributes { get; set; } = new List<ProductAttribute>(); // A collection of attributes associated with the product, such as color, size, material, etc.

    }
}
