using System;

namespace ProductInventoryManager.Models
{
    public class ClothingProduct : Product
    {
        public string Size { get; set; }

        public ClothingProduct()
        {
            Category = "Clothing";
        }

        public override string GetProductDetails()
        {
            return $"Size: {Size}";
        }
    }
}
