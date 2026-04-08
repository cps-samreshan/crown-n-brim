using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CrownAndBrim.Data;
using CrownAndBrim.Models;

namespace CrownAndBrim.Controllers
{
    public class CustomHatController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CustomHatController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var vendors = await _context.VendorProfiles.Where(v => v.AcceptsCustomRequests).ToListAsync();
            ViewBag.Vendors = vendors;
            return View();
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitRequest(int vendorId, string description, string inspirationImageUrl)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var request = new CustomHatRequest
            {
                UserId = user.Id,
                VendorId = vendorId > 0 ? vendorId : null,
                Description = description,
                InspirationImageUrl = inspirationImageUrl,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            _context.CustomHatRequests.Add(request);
            await _context.SaveChangesAsync();

            return RedirectToAction("Confirmation");
        }

        public IActionResult Confirmation()
        {
            return View();
        }
    }
}
