using System.ComponentModel.DataAnnotations;

namespace ProductInventoryAPI.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = "";

        public string Description { get; set; } = "";

        [Range(0.01, 100000)]
        public decimal Price { get; set; }

        [Range(0, 10000)]
        public int StockQuantity { get; set; }

        public string Category { get; set; } = "";

        public bool IsActive { get; set; } = true;
    }
}