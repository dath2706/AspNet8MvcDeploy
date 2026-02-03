using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using WebApplication1.Models;

namespace WebApplication1.ViewModels
{
    public class ProductViewModel
    {
        public int ProductId { get; set; }

        [Required]
        public string? ProductName { get; set; }

        [Required]
        public decimal Price { get; set; }

        public string? Description { get; set; }

        // Hình ảnh chính của sản phẩm
        public IFormFile ?MainImageFile { get; set; }
        public string ?MainImage { get; set; }

        public string ?Category { get; set; }
        public string ?Collection { get; set; }

        // Biến thể sản phẩm
        public List<int> ?SelectedSizes { get; set; }
        public List<int> ?SelectedColors { get; set; }

        // Hình ảnh cho từng biến thể
        public List<IFormFile>? VariantImages { get; set; }

        public List<int>? Quantities { get; set; } // Số lượng tồn kho cho từng biến thể

        // Danh sách để hiển thị các kích thước và màu sắc
        public List<Size> AvailableSizes { get; set; } = new List<Size>();
        public List<Color> AvailableColors { get; set; } = new List<Color>();
        //public List<ProductVariantViewModel> ?Variants { get; internal set; }
        public List<ColorVariantViewModel> ?ColorVariants { get;  set; }
    }

}
