using WebApplication1.Models;

namespace WebApplication1.ViewModels
{
    public class CollectionViewModel
    {
        public List<Product> Collection1Products { get; set; } = new List<Product>(); // Khởi tạo rỗng
        public List<Product> Collection2Products { get; set; } = new List<Product>(); // Khởi tạo rỗng
    }

}
