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
    public class OrderController : Controller
    {
        private readonly DoAnContext _context;


        public OrderController(DoAnContext context)
        {
            _context = context;

        }
        public async Task<IActionResult> OrderList()
        {
            var username = User.Identity.Name;
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
            {
                return RedirectToAction("Login", "Users");
            }

            List<Order> orders;

            
            if (user.Role == "Admin" || user.Role == "Employee")
            {
                orders = await _context.Orders.Include(o => o.OrderDetails)
                                              .ThenInclude(od => od.Product)
                                              .ToListAsync();
            }
            else
            {
                // Nếu là khách hàng, chỉ hiển thị đơn hàng của họ
                orders = await _context.Orders.Include(o => o.OrderDetails)
                                              .ThenInclude(od => od.Product)
                                              .Where(o => o.UserId == user.Id)
                                              .ToListAsync();
            }

            var orderViewModels = orders.Select(o => new OrderViewModel
            {
                OrderId = o.OrderId,
                OrderDate = (DateTime)o.OrderDate,
                OrderStatus = o.Status,
                TotalAmount = o.TotalAmount,
                ShippingMethod = o.ShippingMethod,
                PaymentMethod = o.PaymentMethod,
                ShippingCost = o.ShippingCost,
                CustomerName = o.Name,
                CustomerPhone = o.Phone,
                CustomerAddress = o.Address,
                OrderDetails = o.OrderDetails.Select(od => new OrderDetailViewModel
                {
                    ProductName = od.Product.ProductName,
                    ImageUrl = od.Product.Image,
                    Quantity = od.Quantity,
                    Price = od.Price,
                    Total = od.Quantity * od.Price
                }).ToList()
            }).ToList();

            return View(orderViewModels);
        }

        [HttpPost]
        
        public async Task<IActionResult> ApproveOrder(int orderId)
        {
           
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.OrderId == orderId);

            if (order == null)
            {
                return NotFound("Đơn hàng không tồn tại.");
            }

            
            if (order.Status == Order.StatusPending)
            {
                
                order.Status = Order.StatusShipping;

               
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Đơn hàng đã được duyệt và đang giao.";
            }
            else
            {
                TempData["ErrorMessage"] = "Không thể duyệt đơn hàng này.";
            }

            
            return RedirectToAction("OrderList");
        }

    }
}
