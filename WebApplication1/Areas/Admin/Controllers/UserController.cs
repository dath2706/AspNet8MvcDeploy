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
    public class UserController : Controller
    {
        private readonly DoAnContext _context;


        public UserController(DoAnContext context)
        {
            _context = context;

        }
        public async Task<IActionResult> UserList(int page = 1, int pageSize = 10)
        {
            var user = await _context.Users.OrderBy(u => u.Id).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            var totalUsers = await _context.Users.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalUsers / pageSize);
            var model = new UserListViewModel
            {
                Users = user,
                CurrentPage = page,
                TotalPages = totalPages,
            };
            if (model.Users == null || !model.Users.Any())
            {
                // In ra console hoặc log thông báo lỗi
                Console.WriteLine("Danh sách người dùng bị null hoặc không có dữ liệu.");
            }
            return View(model);
        }
        public async Task<IActionResult> DetailUser(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(m => m.Id == id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        [HttpGet]
        public async Task<IActionResult> DeleteUser(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(m => m.Id == id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // POST: Admin/Users/Delete/5
        //[HttpPost]
        //public async Task<IActionResult> deleteUser(int id)
        //{
        //    var user = await _context.Users.FindAsync(id);
        //    if (user != null)
        //    {
        //        _context.Users.Remove(user);
        //        await _context.SaveChangesAsync();
        //        return RedirectToAction("UserList", "User");
        //    }
        //    else
        //    {
        //        return NotFound();
        //    }
        //}
        [HttpPost]
        public async Task<IActionResult> deleteUser(int id)
        {
           
            var user = await _context.Users
                .Include(u => u.Orders) 
                .FirstOrDefaultAsync(u => u.Id == id);

            
            if (user == null)
            {
                return NotFound();
            }

            
            if (user.Orders.Any())
            {
                
                TempData["ErrorMessage"] = "Người dùng này đang có đơn hàng và không thể bị xóa.";
                return RedirectToAction("UserList", "User");
            }

            
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return RedirectToAction("UserList", "User");
        }



        private bool UserExists(int id)
        {
            return _context.Users.Any(e => e.Id == id);
        }
    }
}