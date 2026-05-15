namespace ProductManagement.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Supplier { get; set; } = string.Empty;
        public decimal PurchasePrice { get; set; }
        public decimal SalePrice { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public int CriticalStockLevel { get; set; }
        public string ShelfNumber { get; set; } = string.Empty;
        public byte[]? ImageData { get; set; }
    }
}