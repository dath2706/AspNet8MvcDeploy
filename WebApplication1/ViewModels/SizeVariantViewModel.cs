using System;
using System.Collections.Generic;

using WebApplication1.Models;
namespace WebApplication1.ViewModels
{
    public class SizeVariantViewModel
    {
        public int SizeId { get; set; }
        public string ?SizeName { get; set; }

        public int Quantity { get; set; } 
    }
}
