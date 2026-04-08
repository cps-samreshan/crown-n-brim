using CrownAndBrim.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CrownAndBrim.Data
{
    public static class DbInitializer
    {
        public static async Task Initialize(ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            // Seed Roles
            string[] roleNames = { "Admin", "Vendor", "Customer" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // Seed Admin User
            if (await userManager.FindByEmailAsync("admin@crownnbrim.com") == null)
            {
                var adminUser = new ApplicationUser
                {
                    UserName = "admin@crownnbrim.com",
                    Email = "admin@crownnbrim.com",
                    FullName = "System Administrator",
                    IsAdmin = true,
                    Role = "Admin"
                };
                await userManager.CreateAsync(adminUser, "Admin123!");
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }

            // Seed Vendor User
            ApplicationUser? vendorUser = await userManager.FindByEmailAsync("vendor@crownnbrim.com");
            if (vendorUser == null)
            {
                vendorUser = new ApplicationUser
                {
                    UserName = "vendor@crownnbrim.com",
                    Email = "vendor@crownnbrim.com",
                    FullName = "Master Hatter",
                    IsVendor = true,
                    Role = "Vendor"
                };
                await userManager.CreateAsync(vendorUser, "Vendor123!");
                await userManager.AddToRoleAsync(vendorUser, "Vendor");

                // Create Vendor Profile
                context.VendorProfiles.Add(new VendorProfile
                {
                    UserId = vendorUser.Id,
                    StoreName = "The Crown Foundry",
                    Description = "Purveyors of fine felt and straw. We specialize in custom fits and restorations.",
                    AcceptsCustomRequests = true
                });
                await context.SaveChangesAsync();
            }

            if (context.Products.Any())
            {
                return;   // DB has been seeded with products
            }

            var vendorProfile = await context.VendorProfiles.FirstOrDefaultAsync(vp => vp.UserId == vendorUser.Id);

            var categories = new Category[]
            {
                new Category { Name = "Fedoras", Slug = "fedoras" },
                new Category { Name = "Snapbacks", Slug = "snapbacks" },
                new Category { Name = "Beanies", Slug = "beanies" },
                new Category { Name = "Panamas", Slug = "panamas" }
            };
            
            context.Categories.AddRange(categories);
            await context.SaveChangesAsync();

            var products = new Product[]
            {
                new Product { 
                    Name = "The Midnight Felt", 
                    Description = "A masterclass in shadow and form. Hand-pressed rabbit fur felt, sculpted with a teardrop crown and finished with a raw edge brim. Designed for the nocturnal.", 
                    Price = 245.00m, 
                    StockQuantity = 15, 
                    ImageUrl = "", 
                    Material = "100% Rabbit Fur Felt", 
                    BrimStyle = "Wide Raw-Edge (3.25\")",
                    CategoryId = categories.Single(c => c.Name == "Fedoras").Id,
                    VendorId = vendorProfile?.Id
                },
                new Product { 
                    Name = "The Concrete Canvas", 
                    Description = "Minimalism built for the streets. Heavyweight brushed cotton twill with a flat brim and our signature tonal embroidery hidden under the visor.", 
                    Price = 65.00m, 
                    StockQuantity = 50, 
                    ImageUrl = "", 
                    Material = "Premium Brushed Cotton", 
                    BrimStyle = "Flat Snapback",
                    CategoryId = categories.Single(c => c.Name == "Snapbacks").Id,
                    VendorId = vendorProfile?.Id
                },
                new Product { 
                    Name = "The Alpine Weave", 
                    Description = "Tactile warmth for stark environments. A dense, waffle-knit merino wool blend providing effortless slouch and absolute temperature control.", 
                    Price = 55.00m, 
                    StockQuantity = 100, 
                    ImageUrl = "", 
                    Material = "Merino Wool Blend", 
                    BrimStyle = "Cuffed Slouch",
                    CategoryId = categories.Single(c => c.Name == "Beanies").Id,
                    VendorId = vendorProfile?.Id
                },
                new Product { 
                    Name = "The Havana Ghost", 
                    Description = "Ethereal lightness. Genuine Toquilla straw, hand-woven in Ecuador and blocked with our sharp, modern pinch. Finished with a stark monochromatic grosgrain ribbon.", 
                    Price = 185.00m, 
                    StockQuantity = 10, 
                    ImageUrl = "", 
                    Material = "Toquilla Palm", 
                    BrimStyle = "Classic Panama (2.75\")",
                    CategoryId = categories.Single(c => c.Name == "Panamas").Id,
                    VendorId = vendorProfile?.Id
                }
            };

            context.Products.AddRange(products);
            await context.SaveChangesAsync();
        }
    }
}
