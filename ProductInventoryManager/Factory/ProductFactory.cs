using System;
using ProductInventoryManager.Models;

namespace ProductInventoryManager.Factory
{
    public static class ProductFactory
    {
        public static Product CreateProduct(
            string category,
            string uniqueId,
            string name,
            decimal price,
            int stockQuantity,
            string specificAttribute)
        {
            switch (category)
            {
                case "Electronics":
                    return new ElectronicsProduct
                    {
                        UniqueId = uniqueId,
                        Name = name,
                        Price = price,
                        StockQuantity = stockQuantity,
                        Warranty = specificAttribute
                    };

                case "Clothing":
                    return new ClothingProduct
                    {
                        UniqueId = uniqueId,
                        Name = name,
                        Price = price,
                        StockQuantity = stockQuantity,
                        Size = specificAttribute
                    };

                case "Food":
                    DateTime expiry;
                    if (!DateTime.TryParse(specificAttribute, out expiry))
                    {
                        expiry = DateTime.Today;
                    }

                    return new FoodProduct
                    {
                        UniqueId = uniqueId,
                        Name = name,
                        Price = price,
                        StockQuantity = stockQuantity,
                        ExpiryDate = expiry
                    };

                default:
                    throw new ArgumentException("Unknown product category");
            }
        }
    }
}
