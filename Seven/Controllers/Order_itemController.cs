using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Seven.Data;
using Seven.Models;

namespace Seven.Controllers
{
    public class Order_itemController : Controller
    {
        private readonly AppDbContext _context;

        public Order_itemController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Order_item
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.Order_item.Include(o => o.Order).Include(o => o.Product);
            return View(await appDbContext.ToListAsync());
        }

        // GET: Order_item/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order_item = await _context.Order_item
                .Include(o => o.Order)
                .Include(o => o.Product)
                .FirstOrDefaultAsync(m => m.ProdID == id);
            if (order_item == null)
            {
                return NotFound();
            }

            return View(order_item);
        }

        // GET: Order_item/Create
        public IActionResult Create()
        {
            ViewData["OrderID"] = new SelectList(_context.Order, "ID", "ID");
            ViewData["ProdID"] = new SelectList(_context.Product, "ProdID", "Description");
            return View();
        }

        // POST: Order_item/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,Row_Total,Quantity,OrderID,ProdID")] Order_item order_item)
        {
            if (ModelState.IsValid)
            {
                _context.Add(order_item);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["OrderID"] = new SelectList(_context.Order, "ID", "ID", order_item.OrderID);
            ViewData["ProdID"] = new SelectList(_context.Product, "ProdID", "Description", order_item.ProdID);
            return View(order_item);
        }

        // GET: Order_item/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order_item = await _context.Order_item.FindAsync(id);
            if (order_item == null)
            {
                return NotFound();
            }
            ViewData["OrderID"] = new SelectList(_context.Order, "ID", "ID", order_item.OrderID);
            ViewData["ProdID"] = new SelectList(_context.Product, "ProdID", "Description", order_item.ProdID);
            return View(order_item);
        }

        // POST: Order_item/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,Row_Total,Quantity,OrderID,ProdID")] Order_item order_item)
        {
            if (id != order_item.ProdID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(order_item);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!Order_itemExists(order_item.ProdID))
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
            ViewData["OrderID"] = new SelectList(_context.Order, "ID", "ID", order_item.OrderID);
            ViewData["ProdID"] = new SelectList(_context.Product, "ProdID", "Description", order_item.ProdID);
            return View(order_item);
        }

        // GET: Order_item/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order_item = await _context.Order_item
                .Include(o => o.Order)
                .Include(o => o.Product)
                .FirstOrDefaultAsync(m => m.ProdID == id);
            if (order_item == null)
            {
                return NotFound();
            }

            return View(order_item);
        }

        // POST: Order_item/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var order_item = await _context.Order_item.FindAsync(id);
            if (order_item != null)
            {
                _context.Order_item.Remove(order_item);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool Order_itemExists(int id)
        {
            return _context.Order_item.Any(e => e.ProdID == id);
        }
    }
}
