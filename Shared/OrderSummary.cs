namespace Shared
{
    public class OrderSummary
    {
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public decimal ProductPrice { get; set; }
        public int OrderQty { get; set; }
        public decimal TotalAmount => OrderQty * ProductPrice;
    }
}
