using Microsoft.AspNetCore.Mvc;
using Seven.Models;
using Seven.Extensions;
using System.Collections.Generic;
namespace Seven.Controllers
{
    public class CartController : Controller
    {
        public IActionResult AddToCart(int ProdID, string Name, float Price)
        {
            var cart = HttpContext.Session.GetObjectFromJson<Dictionary<int, Cart>>("Cart") ?? new Dictionary<int, Cart>();
            if (cart.ContainsKey(ProdID))
            {
                cart[ProdID].Quantity += 1;
            }
            else
            {
                cart[ProdID] = new Cart
                {
                    ProdID = ProdID,
                    Name = Name,
                    Price = Price,
                    Quantity = 1
                };
            }
            HttpContext.Session.SetObjectAsJson("Cart", cart);
            return RedirectToAction("Index");
        }
        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetObjectFromJson<Dictionary<int, Cart>>("Cart") ?? new Dictionary<int, Cart>();
            return View(cart.Values.ToList());

        }
        public IActionResult ClearCart()
        {
            HttpContext.Session.Remove("Cart");
            return RedirectToAction("Index");
        }
        public IActionResult RemoveItem(int ProdID)
        {
            var cart = HttpContext.Session.GetObjectFromJson<Dictionary<int, Cart>>("Cart");
            if (cart != null && cart.ContainsKey(ProdID))
            {
                cart.Remove(ProdID);
                HttpContext.Session.SetObjectAsJson("Cart", cart);
            }
            return RedirectToAction("Index");
        }
        public IActionResult IncreaseQuantity(int ProdID)
        {
            var cart = HttpContext.Session.GetObjectFromJson<Dictionary<int, Cart>>("Cart");

            if (cart != null && cart.ContainsKey(ProdID))
            {
                cart[ProdID].Quantity += 1;
                HttpContext.Session.SetObjectAsJson("Cart", cart);
            }

            return RedirectToAction("Index");
        }
        public IActionResult DecreaseQuantity(int ProdID)
        {
            var cart = HttpContext.Session.GetObjectFromJson<Dictionary<int, Cart>>("Cart");

            if (cart != null && cart.ContainsKey(ProdID))
            {
                cart[ProdID].Quantity -= 1;

                if (cart[ProdID].Quantity <= 0)
                {
                    cart.Remove(ProdID);
                }

                HttpContext.Session.SetObjectAsJson("Cart", cart);
            }

            return RedirectToAction("Index");
        }
    }
}

//using Microsoft.AspNetCore.Mvc;
//using Seven.Data;
//using Seven.Models;
//using Seven.Extensions;
//using System.Collections.Generic;
//using Microsoft.EntityFrameworkCore;
//namespace Seven.Controllers
//{
//    public class CartController : Controller
//    {
//        private readonly AppDbContext _context;

//        public CartController(AppDbContext context)
//        {
//            _context = context;
//        }
//        public IActionResult AddToCart(int ProdID, string Name, float Price)
//        {
//            var cart = HttpContext.Session.GetObjectFromJson<Dictionary<int, Cart>>("Cart") ?? new Dictionary<int, Cart>();
//            if (cart.ContainsKey(ProdID))
//            {
//                cart[ProdID].Quantity += 1;
//            }
//            else
//            {
//                cart[ProdID] = new Cart
//                {
//                    ProdID = ProdID,
//                    Name = Name,
//                    Price = Price,
//                    Quantity = 1
//                };
//            }
//            HttpContext.Session.SetObjectAsJson("Cart", cart);
//            return RedirectToAction("Index");
//        }
//        public IActionResult Index()
//        {
//            var cart = HttpContext.Session.GetObjectFromJson<Dictionary<int, Cart>>("Cart") ?? new Dictionary<int, Cart>();
//            return View(cart.Values.ToList());
//        }
//        public IActionResult ClearCart()
//        {
//            HttpContext.Session.Remove("Cart");
//            return RedirectToAction("Index");
//        }
//        public IActionResult RemoveItem(int ProdID)
//        {
//            var cart = HttpContext.Session.GetObjectFromJson<Dictionary<int, Cart>>("Cart");
//            if (cart != null && cart.ContainsKey(ProdID))
//            {
//                cart.Remove(ProdID);
//                HttpContext.Session.SetObjectAsJson("Cart", cart);
//            }
//            return RedirectToAction("Index");
//        }
//        public IActionResult IncreaseQuantity(int ProdID)
//        {
//            var cart = HttpContext.Session.GetObjectFromJson<Dictionary<int, Cart>>("Cart");

//            if (cart != null && cart.ContainsKey(ProdID))
//            {
//                cart[ProdID].Quantity += 1;
//                HttpContext.Session.SetObjectAsJson("Cart", cart);
//            }

//            return RedirectToAction("Index");
//        }
//        public IActionResult DecreaseQuantity(int ProdID)
//        {
//            var cart = HttpContext.Session.GetObjectFromJson<Dictionary<int, Cart>>("Cart");

//            if (cart != null && cart.ContainsKey(ProdID))
//            {
//                cart[ProdID].Quantity -= 1;

//                if (cart[ProdID].Quantity <= 0)
//                {
//                    cart.Remove(ProdID);
//                }

//                HttpContext.Session.SetObjectAsJson("Cart", cart);
//            }

//            return RedirectToAction("Index");
//        }
//        [HttpPost]
//        public IActionResult OrderNow(int productId)
//        {
//            int userId = 1;

//            var cart = HttpContext.Session.GetObjectFromJson<Dictionary<int, Cart>>("Cart");

//            if (cart == null || !cart.Any())
//            {
//                TempData["OrderError"] = "Cart is empty.";
//                return RedirectToAction("Index");
//            }

//            var order = new Order
//            {
//                UserID = userId,
//                Created_at = DateTime.Now,
//                Discount = 0,
//                Total_Price = cart.Values.Sum(item => (item.Price) * item.Quantity),
//                Order_items = cart.Values.Select(item => new Order_item
//                {
//                    ProdID = item.ProdID,
//                    Quantity = item.Quantity,
//                    Row_Total = (item.Price) * item.Quantity
//                }).ToList()
//            };

//            _context.Order.Add(order);
//            _context.SaveChanges();

//            HttpContext.Session.Remove("Cart");

//            TempData["OrderSuccess"] = "Order placed successfully!";
//            return RedirectToAction("Index", "Products");
//        }
//    }
//}
