
using System;
using System.Collections.Generic;

using WebApplication1.Models;
namespace WebApplication1.ViewModels
{
    public class ColorVariantViewModel
    {
        public int ColorId { get; set; }
        public string ?ColorName { get; set; }
        public string ?ColorImage { get; set; }
        public IFormFile ?ColorImageFile { get; set; }
        
        public List<SizeVariantViewModel> ?SizeVariants { get; set; }
    }
}
