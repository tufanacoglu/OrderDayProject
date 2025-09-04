namespace OrderDayProject.Entities
{
    public class Order
    {
        public int OrderId { get; set; }
        public string CustomerName { get; set; }
        public string ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public int OrderCount { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; }
    }
}
