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
using Microsoft.AspNetCore.Hosting;
using static System.Net.Mime.MediaTypeNames;


namespace WebApplication1.Controllers
{
    public class ProductsController : Controller
    {
        private readonly DoAnContext _context;

        public ProductsController(DoAnContext context)
        {
            _context = context;
            
        }


        //GET: Products
       [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products
                .ToListAsync();

            return View(products);
        }

        public async Task<IActionResult> Collection()
        {
            
            var collection1Products = _context.Products.Where(p => p.Collection == "Collection1");
                
            return View(collection1Products.ToList());
        }

        public IActionResult Tops(string sortOrder = "name_asc") 
    {
        var tops = _context.Products.Where(p => p.Category == "Top");
           

            switch (sortOrder)
        {
            case "newest":
                tops = tops.OrderByDescending(p => p.CreatedAt);
                break;
            case "oldest":
                tops = tops.OrderBy(p => p.CreatedAt);
                break;
            case "name_asc":
                tops = tops.OrderBy(p => p.ProductName);
                break;
            case "name_desc":
                tops = tops.OrderByDescending(p => p.ProductName);
                break;
            case "price_asc":
                tops = tops.OrderBy(p => p.Price);
                break;
            case "price_desc":
                tops = tops.OrderByDescending(p => p.Price);
                break;
            default:
                tops = tops.OrderBy(p => p.ProductName);
                break;
        }
        
        return View(tops.ToList());
    }



        public IActionResult Bottoms(string sortOrder)
        {
            var bottoms = _context.Products.Where(p => p.Category == "Bottom").ToList();

            switch (sortOrder)
            {
                case "newest":
                    bottoms = bottoms.OrderByDescending(p => p.CreatedAt).ToList(); 
                    break;
                case "oldest":
                    bottoms = bottoms.OrderBy(p => p.CreatedAt).ToList(); 
                    break;
                case "name_asc":
                    bottoms = bottoms.OrderBy(p => p.ProductName).ToList(); 
                    break;
                case "name_desc":
                    bottoms = bottoms.OrderByDescending(p => p.ProductName).ToList(); 
                    break;
                case "price_asc":
                    bottoms = bottoms.OrderBy(p => p.Price).ToList(); 
                    break;
                case "price_desc":
                    bottoms = bottoms.OrderByDescending(p => p.Price).ToList(); 
                    break;
                default:
                    bottoms = bottoms.OrderBy(p => p.ProductName).ToList(); 
                    break;
            }

            return View(bottoms);
        }
        public IActionResult Nofound() { return View(); }

        public async Task<IActionResult> ShopAll(string sortOrder)
        {
            var products = await _context.Products.ToListAsync(); 

           
            switch (sortOrder)
            {
                case "newest":
                    products = products.OrderByDescending(p => p.CreatedAt).ToList();
                    break;
                case "oldest":
                    products = products.OrderBy(p => p.CreatedAt).ToList();
                    break;
                case "name_asc":
                    products = products.OrderBy(p => p.ProductName).ToList();
                    break;
                case "name_desc":
                    products = products.OrderByDescending(p => p.ProductName).ToList();
                    break;
                case "price_asc":
                    products = products.OrderBy(p => p.Price).ToList();
                    break;
                case "price_desc":
                    products = products.OrderByDescending(p => p.Price).ToList();
                    break;
                default:
                    products = products.OrderBy(p => p.ProductName).ToList(); 
                    break;
            }

           
            return View(products);
        }

        public async Task<IActionResult> AllProduct(string search)
        {
            if (string.IsNullOrEmpty(search))
            {

                return View(new List<Product>());
            }
            var products = _context.Products.AsQueryable(); 
            products = products.Where(p => p.ProductName.Contains(search)); 

            ViewBag.Search = search;

           
            return View(await products.ToListAsync()); 
        }

        public async Task<IActionResult> DetailsProduct(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .FirstOrDefaultAsync(m => m.ProductId == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }






        // GET: Products/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .FirstOrDefaultAsync(m => m.ProductId == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);

        }


        [Authorize(Roles = "Admin")]
        // GET: Products/Create
        public IActionResult Create()
        {
            return View();
        }

        //// POST: Products/Create
        //// To protect from overposting attacks, enable the specific properties you want to bind to.
        //// For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProductId,ProductName,Price,Description,Image,Category,CreatedAt,Collection")] Product product, IFormFile Image)
        {
            if (ModelState.IsValid)
            {

                if (Image != null && Image.Length > 0)
                {

                    var fileName = Path.GetFileName(Image.FileName);

                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);

                    //var stream = new FileStream(filePath, FileMode.Create);
                    //await Image.CopyToAsync(stream);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await Image.CopyToAsync(stream);
                    }

                    product.Image = fileName;
                }

                _context.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = _context.Products.Find(id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edits(int id, [Bind("ProductId,ProductName,Price,Description,Category,Collection")] Product product, IFormFile? Image)
        {
            if (id != product.ProductId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var existingProduct = _context.Products.Find(id);
                if (existingProduct == null)
                {
                    return NotFound();
                }

                
                existingProduct.ProductName = product.ProductName;
                existingProduct.Price = product.Price;
                existingProduct.Description = product.Description;
                existingProduct.Category = product.Category;
                existingProduct.Collection = product.Collection;

               
                if (Image != null)
                {
                    
                    var fileName = Path.GetFileName(Image.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images", fileName);

                    
                    var uniqueFileName = Guid.NewGuid().ToString() + "_" + fileName;
                    var uniqueFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images", uniqueFileName);

                    using (var stream = new FileStream(uniqueFilePath, FileMode.Create))
                    {
                        Image.CopyTo(stream);
                    }

                    
                    existingProduct.Image = uniqueFileName;
                }

                
                _context.Products.Update(existingProduct);
                _context.SaveChanges();

                
                return RedirectToAction(nameof(Index));
            }

            return View(product);
        }

        [HttpGet]
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = _context.Products.FirstOrDefault(p => p.ProductId == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }


        // POST: Products/Delete/5
        //[HttpPost, ActionName("Delete")]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> DeleteConfirmed(int id)
        //{
        //    var product = await _context.Products.FindAsync(id);
        //    if (product != null)
        //    {
        //        _context.Products.Remove(product);
        //    }

        //    await _context.SaveChangesAsync();
        //    return RedirectToAction(nameof(Index));
        //}

        //private bool ProductExists(int id)
        //{
        //    return _context.Products.Any(e => e.ProductId == id);
        //}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            
            var product = await _context.Products
                .Include(p => p.OrderDetails) 
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product != null)
            {
                
                if (product.OrderDetails.Any())
                {
                    
                    TempData["ErrorMessage"] = "Sản phẩm đang được đặt hàng không thể xóa";
                    return RedirectToAction(nameof(Index)); 
                }

                
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

    }
}
