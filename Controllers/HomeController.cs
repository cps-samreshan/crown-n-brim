using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CrownAndBrim.Data;
using CrownAndBrim.Models;
using System.Diagnostics;

namespace CrownAndBrim.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        // The Editorial Home Page
        public async Task<IActionResult> Index()
        {
            // Fetch featured products (e.g. top 4) - simplified logic for demo
            var featuredProducts = await _context.Products
                .Include(p => p.Category)
                .Take(4)
                .ToListAsync();

            return View(featuredProducts);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
