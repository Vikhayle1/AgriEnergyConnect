using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AgriEnergyConnect.Models;

namespace AgriEnergyConnect.Controllers
{
    public class ProductController : Controller
    {
        private readonly AgriEnergyContext _context;
        private readonly IHttpContextAccessor accessContext;
        public ProductController(AgriEnergyContext context, IHttpContextAccessor accessContext)
        {
            _context = context;
            this.accessContext = accessContext;
        }

        [HttpPost]
        public IActionResult AddToCart(int id)
        {
            if (accessContext.HttpContext.Session.GetString("currentUser") != null)
            {
                if (id == null)
                {
                    return NotFound();
                }// end not found

                string user = accessContext.HttpContext.Session.GetString("currentUser");

                // create view to select quantity 

                ShoppingCart newCart = new ShoppingCart
                {
                    Uuid = user,
                    ProductId = id,
                    Quantity = 1,
                    IsPurchased = false

                }; // create new cart

                _context.ShoppingCarts.Add(newCart);
                _context.SaveChanges();

                var productName = (from Product in _context.Products where Product.ProductId.Equals(id) select Product.ProductName).FirstOrDefault();

                // create temp data to hold display message for user
                TempData["ProductAdded"] = $"{productName} Successfully Added To Cart";
                return RedirectToAction("Index");
            }
            else
            {
                // if user is not logged in redirect them to the login page
                TempData["LoginFirst"] = "Please Login First";
                return RedirectToAction("Login", "Auth");
            }//

        }// end add to cart

        // GET: Product
        public async Task<IActionResult> Index(string searchBy, string search)
        {

            if (searchBy == "ProductName")
            {
                return View(_context.Products.Where(x => x.ProductName.Contains(search) || search == null).ToList());
            }
            else if (searchBy == "TypeOfproduct")
            {
                return View(_context.Products.Where(x => x.TypeOfproduct.Contains(search) || search == null).ToList());
            }
            else if (searchBy == "Date")
            {
                return View(_context.Products.Where(x => x.Price.ToString().Contains(search) || search == null).ToList());
            }
            else 
            {
                return View(_context.Products.Where(x => x.Price.ToString().Contains(search) || search == null).ToList());
            }
           

        }

        // GET: Product/Details/5
        public async Task<IActionResult> Details(int id)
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

        // GET: Product/Create
        public IActionResult Create()
        {
            string user = accessContext.HttpContext.Session.GetString("currentUser");
            int level = _context.Users.Where(u => u.Uuid.Equals(user)).Select(u => u.Level).FirstOrDefault();

            if (level == 0 || level == 2)
            { return View(); }
            else
            {
                ViewBag.Error = "Must Be Registered to Access";
                return RedirectToAction("Index");
            }

        }

        // POST: Product/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProductID,ProductName,Description,Price,TypeOfproduct,AvailableQuantity,ImageUrl")] Product product)
        {
            product.Plant = "Plant";
            string user = accessContext.HttpContext.Session.GetString("currentUser");
            int level = _context.Users.Where(u => u.Uuid.Equals(user)).Select(u => u.Level).FirstOrDefault();

            if (level == 0 || level == 2)
            {
                if (ModelState.IsValid)
                {
                    _context.Add(product);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                return View(product);
            }
            else
            {
                ViewBag.Error = "Must Be ADMIN to Access";
                return RedirectToAction("Index");
            }

        }

        // GET: Product/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            string user = accessContext.HttpContext.Session.GetString("currentUser");
            int level = _context.Users.Where(u => u.Uuid.Equals(user)).Select(u => u.Level).FirstOrDefault();

            if (level == 0)
            {
                if (id == null)
                {
                    return NotFound();
                }

                var product = await _context.Products.FindAsync(id);
                if (product == null)
                {
                    return NotFound();
                }
                return View(product);
            }
            else
            {
                ViewBag.Error = "Must Be ADMIN to Access";
                return RedirectToAction("Index");
            }

        }

        // POST: Product/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ProductID,ProductName,Description,Price,plant,TypeOfplant,AvailableQuantity,ImageUrl")] Product product)
        {
            string user = accessContext.HttpContext.Session.GetString("currentUser");
            int level = _context.Users.Where(u => u.Uuid.Equals(user)).Select(u => u.Level).FirstOrDefault();

            if (level == 0 )
            {
                if (id != product.ProductId)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    try
                    {
                        _context.Update(product);
                        await _context.SaveChangesAsync();
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!ProductExists(product.ProductId))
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
                return View(product);
            }
            else
            {
                ViewBag.Error = "Must Be ADMIN to Access";
                return RedirectToAction("Index");
            }

        }

        // GET: Product/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            string user = accessContext.HttpContext.Session.GetString("currentUser");
            int level = _context.Users.Where(u => u.Uuid.Equals(user)).Select(u => u.Level).FirstOrDefault();

            if (level == 0)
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
            else
            {
                ViewBag.Error = "Must Be ADMIN to Access";
                return RedirectToAction("Index");
            }

        }

        // POST: Product/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            string user = accessContext.HttpContext.Session.GetString("currentUser");
            int level = _context.Users.Where(u => u.Uuid.Equals(user)).Select(u => u.Level).FirstOrDefault();

            if (level == 0)
            {
                var product = await _context.Products.FindAsync(id);
                if (product != null)
                {
                    _context.Products.Remove(product);
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ViewBag.Error = "Must Be ADMIN to Access";
                return RedirectToAction("Index");
            }

        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.ProductId == id);
        }
    }
}