using ProductInventoryManager.Models;

namespace ProductInventoryManager.Adapters
{
    public class ExternalItemAdapter : IProductAdapter
    {
        private readonly ExternalItem _external;

        public ExternalItemAdapter(ExternalItem external)
        {
            _external = external;
        }

        public Product ConvertToProduct()
        {
            return new ElectronicsProduct
            {
                UniqueId = _external.Code,
                Name = _external.Title,
                Price = (decimal)_external.Cost,
                Warranty = _external.ExtraInfo,
                StockQuantity = 1
            };
        }
    }
}
