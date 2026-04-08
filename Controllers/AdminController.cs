using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CrownAndBrim.Data;

namespace CrownAndBrim.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var vendorsCount = await _context.VendorProfiles.CountAsync();
            var productsCount = await _context.Products.CountAsync();
            var ordersCount = await _context.Orders.CountAsync();
            
            ViewBag.VendorsCount = vendorsCount;
            ViewBag.ProductsCount = productsCount;
            ViewBag.OrdersCount = ordersCount;

            return View();
        }

        public async Task<IActionResult> Vendors()
        {
            var vendors = await _context.VendorProfiles.Include(v => v.User).ToListAsync();
            return View(vendors);
        }

        public async Task<IActionResult> Products()
        {
            var products = await _context.Products.Include(p => p.Vendor).Include(p => p.Category).ToListAsync();
            return View(products);
        }
    }
}
