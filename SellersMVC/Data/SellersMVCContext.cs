using Microsoft.EntityFrameworkCore;

namespace SellersMVC.Data
{
    public class SellersMVCContext : DbContext
    {

        public SellersMVCContext (DbContextOptions<SellersMVCContext> options)
            : base(options)
        {
        }
        public DbSet<Models.Seller> Seller { get; set; } = default!;
    }
}
