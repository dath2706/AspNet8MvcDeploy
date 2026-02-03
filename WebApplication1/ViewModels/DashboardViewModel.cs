namespace WebApplication1.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalOrders { get; set; }
        public int TotalProducts { get; set; }
        public int TotalUsers { get; set; }
        public List<OrderViewModel> RecentOrders { get; set; }
    }
}
