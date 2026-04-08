using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using CrownAndBrim.Data;
using CrownAndBrim.Models.ViewModels;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using CrownAndBrim.Models;

namespace CrownAndBrim.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        private List<CartItemViewModel> GetCartItems()
        {
            var cartSession = HttpContext.Session.GetString("Cart");
            if (string.IsNullOrEmpty(cartSession))
            {
                return new List<CartItemViewModel>();
            }
            return JsonSerializer.Deserialize<List<CartItemViewModel>>(cartSession) ?? new List<CartItemViewModel>();
        }

        private void SaveCartItems(List<CartItemViewModel> cart)
        {
            HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(cart));
        }

        public IActionResult Index()
        {
            var cart = GetCartItems();
            return View(cart);
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null) return NotFound();

            var cart = GetCartItems();
            var existingItem = cart.FirstOrDefault(c => c.ProductId == productId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItemViewModel
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    ImageUrl = product.ImageUrl,
                    UnitPrice = product.Price,
                    Quantity = quantity,
                    Material = product.Material,
                    BrimStyle = product.BrimStyle
                });
            }

            SaveCartItems(cart);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult RemoveFromCart(int productId)
        {
            var cart = GetCartItems();
            var itemToRemove = cart.FirstOrDefault(c => c.ProductId == productId);
            if (itemToRemove != null)
            {
                cart.Remove(itemToRemove);
                SaveCartItems(cart);
            }
            return RedirectToAction("Index");
        }

        [Authorize]
        [HttpGet]
        public IActionResult Checkout()
        {
            var cart = GetCartItems();
            if (!cart.Any()) return RedirectToAction("Index");

            var model = new CheckoutViewModel
            {
                CartItems = cart,
                Subtotal = cart.Sum(c => c.TotalPrice)
            };
            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            var cart = GetCartItems();
            if (!cart.Any()) return RedirectToAction("Index");

            // Dummy Payment Validation (In reality, interact with Stripe API here)
            if (string.IsNullOrEmpty(model.CardNumber) || string.IsNullOrEmpty(model.ExpiryDate) || string.IsNullOrEmpty(model.CVV))
            {
                ModelState.AddModelError("", "Please enter valid dummy payment details.");
                model.CartItems = cart;
                model.Subtotal = cart.Sum(c => c.TotalPrice);
                return View(model);
            }

            // Create Order
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var order = new Order
            {
                UserId = userId!,
                TotalAmount = cart.Sum(c => c.TotalPrice) + model.ShippingFee,
                Status = "Pending",
                OrderDate = DateTime.UtcNow
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync(); 

            // Create Order Items
            foreach (var item in cart)
            {
                _context.OrderItems.Add(new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                });
            }
            await _context.SaveChangesAsync();

            // Clear Cart
            HttpContext.Session.Remove("Cart");

            return RedirectToAction("OrderConfirmation", new { orderId = order.Id });
        }

        [Authorize]
        public IActionResult OrderConfirmation(int orderId)
        {
            ViewBag.OrderId = orderId;
            return View();
        }
    }
}
