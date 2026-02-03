namespace WebApplication1.ViewModels
{
    public class OrderViewModel
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string ?OrderStatus { get; set; }
        public string ?ShippingMethod { get; set; }
        public string ?PaymentMethod {  get; set; }
        public string ?CustomerName { get; set; }
        public string ?CustomerPhone { get; set; }
        public string? CustomerAddress { get; set; }
        public decimal ShippingCost { get; set; } 
        public decimal TotalAmount { get; set; } 
        public List<OrderDetailViewModel> OrderDetails { get; set; }
    }


}
