using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApplication1.Models;
using WebApplication1.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        private readonly DoAnContext _context;

        public HomeController(DoAnContext context)
        {
            _context = context;
        }


        public async Task<IActionResult> Index()
        {
           
            var collection1Products = await _context.Products
                .Where(p => p.Collection == "Collection1")
                .ToListAsync();

           
            var collection2Products = await _context.Products
                .Where(p => p.Collection == "Collection2")
                .ToListAsync();

           
            var viewModel = new CollectionViewModel
            {
                Collection1Products = collection1Products,
                Collection2Products = collection2Products
            };

            return View(viewModel);
        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home"); // Chuyển hướng về trang chính sau khi đăng xuất
        }
    }
}
