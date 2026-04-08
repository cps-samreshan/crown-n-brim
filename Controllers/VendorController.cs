using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CrownAndBrim.Data;
using CrownAndBrim.Models;

namespace CrownAndBrim.Controllers
{
    [Authorize(Roles = "Vendor")]
    public class VendorController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public VendorController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private async Task<VendorProfile?> GetCurrentVendorAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return null;
            return await _context.VendorProfiles.FirstOrDefaultAsync(v => v.UserId == user.Id);
        }

        public async Task<IActionResult> Index()
        {
            var vendor = await GetCurrentVendorAsync();
            if (vendor == null) return NotFound("Vendor profile not found.");

            var products = await _context.Products.Where(p => p.VendorId == vendor.Id).ToListAsync();
            var customRequests = await _context.CustomHatRequests.Where(r => r.VendorId == vendor.Id).ToListAsync();

            ViewBag.ProductsCount = products.Count;
            ViewBag.RequestsCount = customRequests.Count;
            
            return View(vendor);
        }

        public async Task<IActionResult> Products()
        {
            var vendor = await GetCurrentVendorAsync();
            if (vendor == null) return NotFound();

            var products = await _context.Products.Where(p => p.VendorId == vendor.Id).Include(p => p.Category).ToListAsync();
            return View(products);
        }

        public async Task<IActionResult> CustomRequests()
        {
            var vendor = await GetCurrentVendorAsync();
            if (vendor == null) return NotFound();

            var requests = await _context.CustomHatRequests.Where(r => r.VendorId == vendor.Id).Include(r => r.User).ToListAsync();
            return View(requests);
        }
    }
}
