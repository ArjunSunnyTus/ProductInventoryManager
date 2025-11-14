using System;

namespace ProductInventoryManager.Models
{
    public class ElectronicsProduct : Product
    {
        public string Warranty { get; set; }

        public ElectronicsProduct()
        {
            Category = "Electronics";
        }

        public override string GetProductDetails()
        {
            return $"Warranty: {Warranty}";
        }
    }
}
