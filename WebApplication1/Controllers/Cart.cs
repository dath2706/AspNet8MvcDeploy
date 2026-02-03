using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.ViewModels;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace WebApplication1.Controllers
{
    public class CartController : Controller
    {
        private readonly DoAnContext _context;

        public CartController(DoAnContext context)
        {
            _context = context;
        }

        // Xem giỏ hàng
        public async Task<IActionResult> Index()
        {
            // Lấy username của người dùng đang đăng nhập
            var username = User.Identity.Name;

            if (string.IsNullOrEmpty(username))
            {
                // Nếu không có người dùng đăng nhập, chuyển hướng về trang đăng nhập hoặc hiển thị thông báo
                return RedirectToAction("Login", "Users");
            }

            // Tìm UserId dựa trên username
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
            {
                // Nếu không tìm thấy user, trả về lỗi hoặc thông báo
                return NotFound();
            }

            // Lấy các mục giỏ hàng của người dùng
            var cartItems = await _context.Carts
                .Where(c => c.UserId == user.Id) // Điều kiện theo UserId
                .Include(c => c.Product) // Bao gồm thông tin sản phẩm
                .ToListAsync();

            return View(cartItems);
        }

        // Thêm sản phẩm vào giỏ hàng
        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity)
        {
            try
            {
                // Lấy username của người dùng đăng nhập
                var username = User.Identity.Name;

                if (string.IsNullOrEmpty(username))
                {
                    return RedirectToAction("Login", "Users");
                }

                // Tìm user theo username
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);

                if (user == null)
                {
                    return NotFound();
                }

                // Tìm sản phẩm theo productId
                var product = await _context.Products.FindAsync(productId);
                if (product == null)
                {
                    TempData["ErrorMessage"] = "Sản phẩm không tồn tại.";
                    return RedirectToAction("Index", "Cart");
                }

                // Kiểm tra xem sản phẩm đã có trong giỏ hàng của người dùng chưa
                var cartItem = await _context.Carts
                    .FirstOrDefaultAsync(c => c.ProductId == productId && c.UserId == user.Id);

                if (cartItem != null)
                {
                    // Nếu đã có, cập nhật số lượng
                    cartItem.Quantity += quantity; // Cập nhật số lượng
                    _context.Carts.Update(cartItem);
                }
                else
                {
                    // Nếu chưa có, thêm mới vào giỏ hàng
                    cartItem = new Cart
                    {
                        ProductId = productId,
                        Quantity = quantity,
                        UserId = user.Id,
                        Price = (decimal)product.Price * quantity,
                    };
                    _context.Carts.Add(cartItem);
                }

                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Cart");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi thêm sản phẩm vào giỏ hàng: " + ex.Message;
                return RedirectToAction("Index", "Cart");
            }
        }




        // Xóa sản phẩm khỏi giỏ hàng
        public async Task<IActionResult> RemoveFromCart(int cartId)
        {
            var username = User.Identity.Name;
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Login", "Account");
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null)
            {
                return NotFound();
            }

            var cartItem = await _context.Carts
                .FirstOrDefaultAsync(c => c.CartId == cartId && c.UserId == user.Id);

            if (cartItem != null)
            {
                _context.Carts.Remove(cartItem);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> UpdateQuantity(int cartId, int quantity)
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

            var cartItem = await _context.Carts
                .FirstOrDefaultAsync(c => c.CartId == cartId && c.UserId == user.Id);

            if (cartItem != null)
            {
                if (cartItem.Quantity == 1 && quantity <= 0)
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    cartItem.Quantity += quantity;
                    _context.Carts.Update(cartItem);
                    await _context.SaveChangesAsync();
                }
            }
            return RedirectToAction(nameof(Index));
        }

    }
}
