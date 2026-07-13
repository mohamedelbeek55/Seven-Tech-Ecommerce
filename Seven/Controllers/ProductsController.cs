using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Seven.Data;
using Seven.Models;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace Seven.Controllers
{
    public class ProductsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ProductsController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty]
        public IFormFile? ImageFile { get; set; }

        // GET: Products
        public async Task<IActionResult> Index(string? searchQuery, string? sortOrder, int page = 1, int pageSize = 10)
        {
            var productsQuery = _context.Product
                                        .Include(p => p.Brand)
                                        .Include(p => p.Category)
                                        .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                productsQuery = productsQuery.Where(p =>
                    p.Name.Contains(searchQuery) ||
                    p.Description.Contains(searchQuery) ||
                    p.Brand.Name.Contains(searchQuery) ||
                    p.Category.Name.Contains(searchQuery));
            }

            ViewData["PriceSortParam"] = sortOrder == "price_asc" ? "price_desc" : "price_asc";
            ViewData["CurrentSort"] = sortOrder;
            ViewData["SearchQuery"] = searchQuery;

            if (sortOrder == "price_asc")
            {
                productsQuery = productsQuery.OrderBy(p => p.Price);
            }
            else if (sortOrder == "price_desc")
            {
                productsQuery = productsQuery.OrderByDescending(p => p.Price);
            }

            int totalItems = await productsQuery.CountAsync();
            var pagedProducts = await productsQuery.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            ViewData["CurrentPage"] = page;
            ViewData["TotalPages"] = (int)Math.Ceiling((double)totalItems / pageSize);

            return View(pagedProducts);
        }

        // GET: Products/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var product = await _context.Product
                                        .Include(p => p.Brand)
                                        .Include(p => p.Category)
                                        .FirstOrDefaultAsync(m => m.ProdID == id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        // POST: Products/OrderNow
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OrderNow(int productId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Unauthorized();

            var product = await _context.Product.FindAsync(productId);
            if (product == null)
                return NotFound();

            var order = new Order
            {
                UserID = userId,
                Created_at = DateTime.Now,
                Total_Price = product.Price,
                Discount = 0,
                Order_items = new List<Order_item>
                {
                    new Order_item
                    {
                        ProdID = product.ProdID,
                        Quantity = 1,
                        Row_Total = product.Price
                    }
                }
            };

            _context.Order.Add(order);
            await _context.SaveChangesAsync();

            TempData["OrderSuccess"] = "Order placed successfully!";
            return RedirectToAction("Details", new { id = productId });
        }

        // GET: Products/Create
        public IActionResult Create()
        {
            ViewData["BrandID"] = new SelectList(_context.Brand, "ID", "Name");
            ViewData["CategoryID"] = new SelectList(_context.Category, "ID", "Name");
            return View();
        }

        // POST: Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProdID,Name,Description,Price,Instock,CategoryID,BrandID")] Product product)
        {
            if (ImageFile != null && ImageFile.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
                var savePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/products", fileName);

                Directory.CreateDirectory(Path.GetDirectoryName(savePath)!);

                using (var stream = new FileStream(savePath, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }

                product.ImagePath = "/images/products/" + fileName;
            }

            if (ModelState.IsValid)
            {
                _context.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["BrandID"] = new SelectList(_context.Brand, "ID", "Name", product.BrandID);
            ViewData["CategoryID"] = new SelectList(_context.Category, "ID", "Name", product.CategoryID);
            return View(product);
        }

        // GET: Products/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var product = await _context.Product.FindAsync(id);
            if (product == null)
                return NotFound();

            ViewData["BrandID"] = new SelectList(_context.Brand, "ID", "Name", product.BrandID);
            ViewData["CategoryID"] = new SelectList(_context.Category, "ID", "Name", product.CategoryID);
            return View(product);
        }

        // POST: Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ProdID,Name,Description,Price,Instock,CategoryID,BrandID")] Product product)
        {
            if (id != product.ProdID)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(product);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.ProdID))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["BrandID"] = new SelectList(_context.Brand, "ID", "Name", product.BrandID);
            ViewData["CategoryID"] = new SelectList(_context.Category, "ID", "Name", product.CategoryID);
            return View(product);
        }

        // GET: Products/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var product = await _context.Product
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.ProdID == id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Product.FindAsync(id);
            if (product != null)
            {
                _context.Product.Remove(product);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ProductExists(int id)
        {
            return _context.Product.Any(e => e.ProdID == id);
        }
    }
}



//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Rendering;
//using Microsoft.EntityFrameworkCore;
//using Seven.Data;
//using Seven.Models;

//namespace Seven.Controllers
//{

//    public class ProductsController : Controller
//    {
//        private readonly AppDbContext _context;

//        public ProductsController(AppDbContext context)
//        {
//            _context = context;
//        }
//        [BindProperty]
//        public IFormFile? ImageFile { get; set; }

//        // GET: Products
//        public async Task<IActionResult> Index(string? searchQuery, string? sortOrder, int page = 1, int pagesize = 10)
//        {
//            var productsQuery = _context.Product
//                                        .Include(p => p.Brand)
//                                        .Include(p => p.Category)
//                                        .AsQueryable();
//            if (!string.IsNullOrWhiteSpace(searchQuery))
//            {
//                productsQuery = productsQuery.Where(p =>
//                p.Name.Contains(searchQuery) ||
//                p.Description.Contains(searchQuery) ||
//                p.Brand.Name.Contains(searchQuery) ||
//                p.Category.Name.Contains(searchQuery));
//            }
//            ViewData["PriceSortParam"] = sortOrder == "price_asc" ? "price_desc" : "price_asc";
//            ViewData["CurrentSort"] = sortOrder;
//            ViewData["SearchQuery"] = searchQuery;
//            if (sortOrder == "price_asc")
//            {
//                productsQuery = productsQuery.OrderBy(p => p.Price);
//            }
//            else if (sortOrder == "price_desc")
//            {
//                productsQuery = productsQuery.OrderByDescending(p => p.Price);
//            }
//            int totalItems = await productsQuery.CountAsync();
//            var pagedProducts = await productsQuery.Skip((page - 1) * pagesize).Take(pagesize).ToListAsync();
//            ViewData["CurrentPage"] = page;
//            ViewData["TotalPages"] = (int)Math.Ceiling((double)totalItems / pagesize);
//            return View(pagedProducts);

//        }

//        // GET: Products/Details/5
//        public async Task<IActionResult> Details(int? id)
//        {
//            if (id == null)
//            {
//                return NotFound();
//            }

//            var product = await _context.Product
//                .Include(p => p.Brand)
//                .Include(p => p.Category)
//                .FirstOrDefaultAsync(m => m.ProdID == id);
//            if (product == null)
//            {
//                return NotFound();
//            }

//            return View(product);

//        }
//        [HttpPost]
//        [ValidateAntiForgeryToken]


//        // GET: Products/Create
//        public IActionResult Create()
//        {
//            ViewData["BrandID"] = new SelectList(_context.Brand, "ID", "Name");
//            ViewData["CategoryID"] = new SelectList(_context.Category, "ID", "Name");
//            return View();
//        }

//        // POST: Products/Create
//        // To protect from overposting attacks, enable the specific properties you want to bind to.
//        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create([Bind("ProdID,Name,Description,Price,Instock,CategoryID,BrandID")] Product product)
//        {
//            if (ImageFile != null && ImageFile.Length > 0)
//            {
//                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
//                var savePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/products", fileName);


//                Directory.CreateDirectory(Path.GetDirectoryName(savePath)!);

//                using (var stream = new FileStream(savePath, FileMode.Create))
//                {
//                    await ImageFile.CopyToAsync(stream);
//                }

//                product.ImagePath = "/images/products/" + fileName;
//            }

//            if (ModelState.IsValid)
//            {
//                _context.Add(product);
//                await _context.SaveChangesAsync();
//                return RedirectToAction(nameof(Index));
//            }
//            ViewData["BrandID"] = new SelectList(_context.Brand, "ID", "Name", product.BrandID);
//            ViewData["CategoryID"] = new SelectList(_context.Category, "ID", "Name", product.CategoryID);
//            return View(product);

//        }

//        // GET: Products/Edit/5
//        public async Task<IActionResult> Edit(int? id)
//        {
//            if (id == null)
//            {
//                return NotFound();
//            }

//            var product = await _context.Product.FindAsync(id);
//            if (product == null)
//            {
//                return NotFound();
//            }
//            ViewData["BrandID"] = new SelectList(_context.Brand, "ID", "Name", product.BrandID);
//            ViewData["CategoryID"] = new SelectList(_context.Category, "ID", "Name", product.CategoryID);
//            return View(product);
//        }

//        // POST: Products/Edit/5
//        // To protect from overposting attacks, enable the specific properties you want to bind to.
//        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(int id, [Bind("ProdID,Name,Description,Price,Instock,CategoryID,BrandID")] Product product)
//        {
//            if (id != product.ProdID)
//            {
//                return NotFound();
//            }

//            if (ModelState.IsValid)
//            {
//                try
//                {
//                    _context.Update(product);
//                    await _context.SaveChangesAsync();
//                }
//                catch (DbUpdateConcurrencyException)
//                {
//                    if (!ProductExists(product.ProdID))
//                    {
//                        return NotFound();
//                    }
//                    else
//                    {
//                        throw;
//                    }
//                }
//                return RedirectToAction(nameof(Index));
//            }
//            ViewData["BrandID"] = new SelectList(_context.Brand, "ID", "Name", product.BrandID);
//            ViewData["CategoryID"] = new SelectList(_context.Category, "ID", "Name", product.CategoryID);
//            return View(product);
//        }

//        // GET: Products/Delete/5
//        public async Task<IActionResult> Delete(int? id)
//        {
//            if (id == null)
//            {
//                return NotFound();
//            }

//            var product = await _context.Product
//                .Include(p => p.Brand)
//                .Include(p => p.Category)
//                .FirstOrDefaultAsync(m => m.ProdID == id);
//            if (product == null)
//            {
//                return NotFound();
//            }

//            return View(product);
//        }

//        // POST: Products/Delete/5
//        [HttpPost, ActionName("Delete")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DeleteConfirmed(int id)
//        {
//            var product = await _context.Product.FindAsync(id);
//            if (product != null)
//            {
//                _context.Product.Remove(product);
//            }

//            await _context.SaveChangesAsync();
//            return RedirectToAction(nameof(Index));
//        }

//        private bool ProductExists(int id)
//        {
//            return _context.Product.Any(e => e.ProdID == id);
//        }
//    }
//}
