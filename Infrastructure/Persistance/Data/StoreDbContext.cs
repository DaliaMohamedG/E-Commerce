using Domain.Entities.Order_Module;

namespace Persistance.Data
{
    public class StoreDbContext : DbContext
    {
        public StoreDbContext(DbContextOptions<StoreDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AssemplyReference).Assembly);
        }

        // Product Module
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<ProductBrand> productBrands { get; set; } = null!;
        public DbSet<ProductType> productTypes { get; set; } = null!;

        // Order Module
        public DbSet<Order> Orders { get; set; } = null!;
        public DbSet<OrderItem> OrderItems { get; set; } = null!;
        public DbSet<DeliveryMethod> DeliveryMethods { get; set; } = null!;
    }
}
