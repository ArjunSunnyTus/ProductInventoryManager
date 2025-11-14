using ProductInventoryManager.Models;

namespace ProductInventoryManager.Adapters
{
    public interface IProductAdapter
    {
        Product ConvertToProduct();
    }
}
