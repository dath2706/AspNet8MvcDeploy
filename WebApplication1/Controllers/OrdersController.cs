using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using WebApplication1.Models;
using WebApplication1.ViewModels;
using WebApplication1;
using System.Security.Claims;

namespace WebApplication1.Controllers
{
    public class OrdersController : Controller
    {
        private readonly DoAnContext _context;

        public OrdersController(DoAnContext context)
        {
            _context = context;
        }

        

        public async Task<IActionResult> Checkout()
        {
            var username = User.Identity.Name;

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Login", "Users");
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
            {
                return NotFound();
            }

            var cartItems = await _context.Carts
                .Include(c => c.Product) // Join với bảng Products
                .Where(c => c.UserId == user.Id)
                .ToListAsync();

            // Kiểm tra xem giỏ hàng có rỗng không
            if (!cartItems.Any())
            {
                return NotFound("Giỏ hàng rỗng."); // Đảm bảo không có mục nào trong giỏ hàng
            }

            // Tính tổng số tiền, xử lý giá trị nullable của Price
            decimal totalAmount = (decimal)cartItems.Sum(item => item.Price * item.Quantity);

            // Tạo ViewModel và truyền dữ liệu vào
            var checkoutViewModel = new CheckoutViewModel
            {
                CartItems = cartItems,
                TotalAmount = totalAmount,
                Name = string.Empty, 
                Phone = string.Empty, 
                Address = string.Empty, 
                PaymentMethod = string.Empty,
                ShippingMethod = string.Empty
            };

            return View(checkoutViewModel);
        }



        [HttpPost]
        public async Task<IActionResult> ConfirmOrder(CheckoutViewModel model)
        {
            var username = User.Identity.Name;

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Login", "Users");
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            var cartItems = await _context.Carts.Where(c => c.UserId == user.Id).ToListAsync();

            if (!cartItems.Any())
            {
                return NotFound("Giỏ hàng rỗng.");
            }

            decimal totalAmount = cartItems.Sum(c => (c.Price ?? 0) * c.Quantity);

            // Tính phí vận chuyển dựa trên phương thức
            decimal shippingCost = model.ShippingMethod == "Giao hàng tiết kiệm" ? 20000 :
                                   model.ShippingMethod == "Giao hàng nhanh" ? 35000 : 0;

            totalAmount += shippingCost; // Cộng phí vận chuyển vào tổng số tiền

            // Tạo đơn hàng mới
            var order = new Order
            {
                UserId = user.Id,
                Name = model.Name,
                Phone = model.Phone,
                Address = model.Address,
                OrderDate = DateTime.Now,
                TotalAmount = totalAmount, // Lưu tổng số tiền bao gồm phí vận chuyển
                PaymentMethod = model.PaymentMethod,
                ShippingMethod = model.ShippingMethod,
                ShippingCost = shippingCost, // Lưu phí vận chuyển
                Status = "Chờ xác nhận"
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // Lưu chi tiết đơn hàng
            foreach (var item in cartItems)
            {
                var orderDetail = new OrderDetail
                {
                    OrderId = order.OrderId,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = item.Price ?? 0
                };

                _context.OrderDetails.Add(orderDetail);
            }

            await _context.SaveChangesAsync();

            // Xóa cart items sau khi đã đặt hàng
            _context.Carts.RemoveRange(cartItems);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Orders");
        }


        public async Task<IActionResult> MyOrders()
        {
           
            var username = User.Identity.Name;

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Login", "Users");
            }

            // Tìm User theo Username
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
            {
                return BadRequest("User not found.");
            }

            
            var orders = await _context.Orders
                .Where(o => o.UserId == user.Id) 
                .Select(o => new OrderViewModel
                {
                    OrderId = o.OrderId,
                    OrderDate = (DateTime)o.OrderDate,
                    OrderStatus = o.Status,
                    TotalAmount= o.TotalAmount,
                    ShippingCost = o.ShippingCost,
                    OrderDetails = o.OrderDetails
                    .Select(od => new OrderDetailViewModel
                    {
                        ProductId = od.ProductId,
                        ProductName = od.Product.ProductName,
                        ImageUrl = od.Product.Image, 
                        Quantity = od.Quantity,
                        Price = od.Price,
                        Total = od.Quantity * od.Price
                    }).ToList()
                }).ToListAsync();

            return View(orders);
        }


        [HttpPost]
        public async Task<IActionResult> CancelOrder(int orderId)
        {
            var username = User.Identity.Name;

            
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
            {
                return RedirectToAction("Login", "Users");
            }

          
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.OrderId == orderId && o.UserId == user.Id);

            if (order == null)
            {
                return NotFound("Đơn hàng không tồn tại.");
            }

           
            if (order.Status == "Chờ xác nhận")
            {
                order.Status = "Đã hủy";
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Đơn hàng đã được hủy thành công.";
            }
            else
            {
                TempData["ErrorMessage"] = "Không thể hủy đơn hàng đã xác nhận hoặc đã giao.";
            }

            return RedirectToAction("MyOrders", "Orders");
        }

        


        // GET: Order
        //public async Task<IActionResult> Index()
        //{
        //    // Lấy username của người dùng đang đăng nhập
        //    var username = User.Identity.Name;

        //    if (string.IsNullOrEmpty(username))
        //    {
        //        // Nếu không có người dùng đăng nhập, chuyển hướng về trang đăng nhập
        //        return RedirectToAction("Login", "Users");
        //    }

        //    // Tìm UserId dựa trên username
        //    var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);

        //    if (user == null)
        //    {
        //        // Nếu không tìm thấy user, trả về lỗi
        //        return NotFound();
        //    }

        //    // Gửi username qua ViewBag để hiển thị trên View
        //    ViewBag.Username = user.Username;

        //    // Lấy danh sách sản phẩm từ Cart dựa trên UserId
        //    var cartItems = await _context.Carts
        //        .Include(c => c.Product) // Join với bảng Products để lấy thông tin sản phẩm
        //        .Where(c => c.UserId == user.Id)
        //        .ToListAsync();

        //    return View(cartItems); // Trả về view với danh sách sản phẩm trong giỏ hàng
        //}
        //// POST: Order/Create
        //[HttpPost]
        //public async Task<IActionResult> Create(decimal totalAmount)
        //{
        //    // Lấy username của người dùng đăng nhập
        //    var username = User.Identity.Name;

        //    if (string.IsNullOrEmpty(username))
        //    {
        //        return RedirectToAction("Login", "Account");
        //    }

        //    // Tìm UserId dựa trên username
        //    var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
        //    if (user == null)
        //    {
        //        return NotFound();
        //    }

        //    // Lấy các mục giỏ hàng của người dùng
        //    var cartItems = await _context.Carts
        //        .Where(c => c.UserId == user.Id)
        //        .Include(c => c.Product) // Lấy thông tin sản phẩm
        //        .ToListAsync();

        //    if (!cartItems.Any())
        //    {
        //        return NotFound("Giỏ hàng rỗng.");
        //    }

        //    // Tạo đối tượng Orders và lưu vào cơ sở dữ liệu
        //    var order = new Orders
        //    {
        //        UserId = user.Id,
        //        OrderDate = DateTime.Now,
        //        TotalAmount = totalAmount,
        //        Status = "Chờ xác nhận"
        //    };

        //    _context.Orders.Add(order);
        //    await _context.SaveChangesAsync(); // Lưu đơn hàng trước để có OrderId

        //    // Lấy OrderId của đơn hàng vừa được lưu
        //    var orderId = order.OrderId;

        //    // Duyệt qua các sản phẩm trong giỏ hàng và lưu chi tiết đơn hàng
        //    foreach (var item in cartItems)
        //    {
        //        var orderDetails = new OrderDetails
        //        {
        //            OrderId = orderId, // ID đơn hàng
        //            ProductId = item.ProductId, // ID sản phẩm
        //            Quantity = item.Quantity, // Số lượng sản phẩm
        //            Price = item.Product.Price // Giá sản phẩm
        //        };

        //        _context.OrderDetails.Add(orderDetails);
        //    }

        //    await _context.SaveChangesAsync(); // Lưu chi tiết đơn hàng

        //    // Xóa các sản phẩm trong giỏ hàng sau khi đã tạo đơn hàng
        //    _context.Carts.RemoveRange(cartItems);
        //    await _context.SaveChangesAsync(); // Lưu việc xóa sản phẩm khỏi giỏ hàng

        //    return RedirectToAction(nameof(Index)); // Chuyển hướng về trang Index
        //}

    }
}
