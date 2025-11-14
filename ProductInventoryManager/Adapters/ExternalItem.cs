namespace ProductInventoryManager.Adapters
{
    public class ExternalItem
    {
        public string Code { get; set; }          // maps to UniqueId
        public string Title { get; set; }         // maps to Name
        public double Cost { get; set; }          // maps to Price
        public string ExtraInfo { get; set; }     // maps to Warranty/Size/Expiry
    }
}
