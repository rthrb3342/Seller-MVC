using SellersMVC.Models.Enum;
using SellersMVC.Models;

namespace SellersMVC.Data
{
    public class SeedingService
    {

        private readonly SellersMVCContext _context;

        public SeedingService(SellersMVCContext context)
        {
            _context = context;
        }

        public void Seed()
        {
            if (_context.Seller.Any())
            {
                return; // DB has been seeded
            }

            // Sellers
            

            _context.Seller.AddRange(
                new Models.Seller("John Doe", new List<AccountingEntry>
                {
                    new AccountingEntry(AccountingEntryType.Food, 400m),
                    new AccountingEntry(AccountingEntryType.Transport, 150m),
                })


                //new Models.Seller("Jane Smith"),
                //new Models.Seller("Alice Johnson"),
                //new Models.Seller("Bob Brown")
            );
            _context.SaveChanges();
        }
    }
}
