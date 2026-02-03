using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;
using System.ComponentModel.DataAnnotations;
using Microsoft.CodeAnalysis.Scripting;
using Org.BouncyCastle.Crypto.Generators;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;
using WebApplication1.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace WebApplication1.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly DoAnContext _context;
        

        public AdminController(DoAnContext context)
        {
            _context = context;
            
        }

      
       
        public IActionResult AdminDashboard()
        {
            var recentOrders = _context.Orders
                .OrderByDescending(o => o.OrderDate)
                .Take(5)
                .Select(o => new OrderViewModel
                {
                    OrderId = o.OrderId,
                    OrderDate = (DateTime)o.OrderDate,
                    OrderStatus = o.Status,
                    ShippingMethod = o.ShippingMethod,
                    PaymentMethod = o.PaymentMethod,
                    CustomerName = o.Name,
                    CustomerPhone = o.Phone,
                    CustomerAddress = o.Address,
                    ShippingCost = o.ShippingCost,
                    TotalAmount = o.TotalAmount,
                    OrderDetails = o.OrderDetails.Select(od => new OrderDetailViewModel
                    {
                        
                    }).ToList()
                })
                .ToList();

            var model = new DashboardViewModel
            {
                TotalOrders = _context.Orders.Count(),
                TotalProducts = _context.Products.Count(),
                TotalUsers = _context.Users.Count(),
                RecentOrders = recentOrders
            };

            return View(model);
        }


    }
}