using System;

namespace ProductInventoryManager.Models
{
    public abstract class Product
    {
        public string UniqueId { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }

        public abstract string GetProductDetails();
    }
}
