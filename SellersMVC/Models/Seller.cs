using SellersMVC.Models.Enum;

namespace SellersMVC.Models
{
    public class Seller
    {
        public int Id { get; set; }
        public string? Name { get; set; }

        public List<AccountingEntry> ACCEntry { get; set; } = new();

        public Seller(string? name, List<AccountingEntry> accEntry)
        {
            Name = name;
            ACCEntry = accEntry;
        }


    }
}
