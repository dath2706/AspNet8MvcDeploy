using WebApplication1.Models;


namespace WebApplication1.ViewModels
{
    public class CheckoutViewModel
    {
        public IEnumerable<Cart> CartItems { get; set; }
        
        public decimal TotalAmount { get; set; }
        public string? Name { get; set; }
        public string ?Phone { get; set; }
        public string ?Address { get; set; }
        public string ?PaymentMethod { get; set; }
        public decimal ShippingCost { get; set; }
        public string ?ShippingMethod { get; set; }
    }
    
}
