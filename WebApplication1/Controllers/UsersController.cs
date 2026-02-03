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

namespace WebApplication1.Controllers
{
    public class UsersController : Controller
    {
        private readonly DoAnContext _context;
        //private readonly IPasswordHasher<User> _passwordHasher;
        


        public UsersController(DoAnContext context )    
        {
            _context = context;
            //_passwordHasher = new PasswordHasher<User>();

        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var emailExists = await _context.Users.AnyAsync(u => u.Email == model.Email);
                if (emailExists)
                {
                    ModelState.AddModelError("Email", "Email đã tồn tại.");
                    return View(model);
                }
                var user = new User
                {
                    Username = model.Username,
                    Email = model.Email,
                    PasswordHash=model.Password
                };
                _context.Add(user);
                await _context.SaveChangesAsync();
                var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email)
        };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                return RedirectToAction("Index", "Home");
            }
            return View(model);
        }

        //    [HttpGet]
        //    public IActionResult Login()
        //    {
        //        return View();
        //    }

        //    [HttpPost]
        //    [ValidateAntiForgeryToken]
        //    public async Task<IActionResult> Login(string username, string password)
        //    {
        //        // Tìm người dùng theo tên đăng nhập
        //        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);

        //        // Nếu người dùng không tồn tại
        //        if (user == null)
        //        {
        //            ModelState.AddModelError(string.Empty, "Tên người dùng hoặc mật khẩu không đúng.");
        //            return View();
        //        }

        //        // Sử dụng PasswordHasher để kiểm tra mật khẩu
        //        var passwordHasher = new PasswordHasher<User>();
        //        var passwordVerificationResult = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);

        //        if (passwordVerificationResult == PasswordVerificationResult.Failed)
        //        {
        //            // Nếu mật khẩu không đúng
        //            ModelState.AddModelError(string.Empty, "Tên người dùng hoặc mật khẩu không đúng.");
        //            return View();
        //        }

        //        // Tạo các claims để đăng nhập người dùng
        //        var role = user.Role ?? "User";
        //        var claims = new List<Claim>
        //{
        //    new Claim(ClaimTypes.Name, user.Username),
        //    new Claim(ClaimTypes.Email, user.Email),
        //    new Claim(ClaimTypes.Role, role)
        //};

        //        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        //        var principal = new ClaimsPrincipal(identity);

        //        // Đăng nhập người dùng
        //        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        //        // Kiểm tra vai trò và chuyển hướng
        //        if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
        //        {
        //            return RedirectToAction("AdminDashboard", "Admin", new { area = "Admin" });
        //        }

        //        return RedirectToAction("Index", "Home");
        //    }



        //GET: Users/Create
        //public IActionResult Create()
        //{
        //    return View();
        //}

        ////// POST: Users/Create
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create([Bind("Id,Username,PasswordHash,Email,ConfirmPassword,useraddress,userphone")] User user)
        //{
 
        //    var emailExists = await _context.Users.AnyAsync(u => u.Email == user.Email);
        //    if (emailExists)
        //    {
        //        ModelState.AddModelError("Email", "Email đã tồn tại.");
        //        return View(user);
        //    }

        //    if (ModelState.IsValid)
        //    {
        //        user.CreatedAt = DateTime.Now;

        //        _context.Add(user);
        //        await _context.SaveChangesAsync();

        //        var claims = new List<Claim>
        //{
        //    new Claim(ClaimTypes.Name, user.Username),
        //    new Claim(ClaimTypes.Email, user.Email)
        //};

        //        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        //        var principal = new ClaimsPrincipal(identity);
        //        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        //        return RedirectToAction("Index", "Home");
        //    }

        //    return View(user);
        //}

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password)
        {
            
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null || user.PasswordHash != password)
            {
                ModelState.AddModelError(string.Empty, "Tên người dùng hoặc mật khẩu không đúng.");
                return View();
            }
            var role = user.Role ?? "User";
            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, role)
        };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
            if (role.Equals("admin", StringComparison.OrdinalIgnoreCase))
            {

                return RedirectToAction("AdminDashboard", "Admin", new { area = "Admin" });
            }

            return RedirectToAction("Index", "Home");
        }


        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var username = User.Identity.Name;
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // GET: Users
        public async Task<IActionResult> Index()
        {
            return View(await _context.Users.ToListAsync());
        }

        // GET: Users/Details/5


        // GET: Edit
        [HttpGet]
        public async Task<IActionResult> EditProfile(int ?id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }

        //POST: Edit
       [HttpPost]
        public async Task<IActionResult> EditProfile(int id, [Bind("Id,Username,Email,useraddress,userphone")] User user)
        {
            if (id != user.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(user);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UserExists(user.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        private bool UserExists(int id)
        {
            return _context.Users.Any(e => e.Id == id);
        }

    }
}
