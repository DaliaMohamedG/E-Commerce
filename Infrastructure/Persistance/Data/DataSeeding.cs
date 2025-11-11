using System.Text.Json;
using Domain.Contracts;
using Domain.Entities.Identity_Module;
using Microsoft.AspNetCore.Identity;

namespace Persistance.Data
{
    public class DataSeeding : IDataSeeding
    {
        private readonly StoreDbContext _storeDbContext;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public DataSeeding(StoreDbContext storeDbContext, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _storeDbContext = storeDbContext;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task IdentityDataSeed()
        {
            if (!_roleManager.Roles.Any())
            {
                await _roleManager.CreateAsync(new IdentityRole("admin"));
                await _roleManager.CreateAsync(new IdentityRole("superAdmin"));
            }

            if (!_userManager.Users.Any())
            {
                var user1 = new ApplicationUser
                {
                    Email = "mohamed@gmail.com",
                    DisplayName = "Mohamed Ali",
                    PhoneNumber = "01012345678",
                    UserName = "mohamedali",
                    EmailConfirmed = true
                };

                var user2 = new ApplicationUser
                {
                    Email = "noha@gmail.com",
                    DisplayName = "Noha Ali",
                    PhoneNumber = "01098765432",
                    UserName = "nohaali",
                    EmailConfirmed = true
                };

                await _userManager.CreateAsync(user1, "P@ssw0rd");
                await _userManager.CreateAsync(user2, "P@ssw0rd");

                await _userManager.AddToRoleAsync(user1, "admin");
                await _userManager.AddToRoleAsync(user2, "superAdmin");
            }
        }

        public async Task SeedDataAsync()
        {
            try
            {
                var pendingMigrations = await _storeDbContext.Database.GetPendingMigrationsAsync();
                if (pendingMigrations.Any())
                {
                    await _storeDbContext.Database.MigrateAsync();
                }

                if (!_storeDbContext.productBrands.Any())
                {
                    var productBrandData = File.OpenRead("../Persistance/Data/DataSeed/brands.json");
                    var productBrands = await JsonSerializer.DeserializeAsync<List<ProductBrand>>(productBrandData);
                    if (productBrands is not null && productBrands.Any())
                        await _storeDbContext.productBrands.AddRangeAsync(productBrands);
                }

                if (!_storeDbContext.productTypes.Any())
                {
                    var productTypesData = File.OpenRead("../Persistance/Data/DataSeed/types.json");
                    var productTypes = await JsonSerializer.DeserializeAsync<List<ProductType>>(productTypesData);
                    if (productTypes is not null && productTypes.Any())
                        await _storeDbContext.productTypes.AddRangeAsync(productTypes);
                }

                if (!_storeDbContext.Products.Any())
                {
                    var productData = File.OpenRead("../Persistance/Data/DataSeed/products.json");
                    var products = await JsonSerializer.DeserializeAsync<List<Product>>(productData);
                    if (products is not null && products.Any())
                        await _storeDbContext.Products.AddRangeAsync(products);
                }

                await _storeDbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Seeding Error: {ex.Message}");
            }
        }
    }
}
