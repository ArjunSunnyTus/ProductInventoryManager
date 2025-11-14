using System;

namespace ProductInventoryManager.Models
{
    public class FoodProduct : Product
    {
        public DateTime ExpiryDate { get; set; }

        public FoodProduct()
        {
            Category = "Food";
        }

        public override string GetProductDetails()
        {
            return $"Expiry: {ExpiryDate:dd-MMM-yyyy}";
        }
    }
}
