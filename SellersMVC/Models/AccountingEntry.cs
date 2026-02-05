using SellersMVC.Models.Enum;

namespace SellersMVC.Models
{
    public class AccountingEntry
    {
        public AccountingEntryType AccName { get; set; }
        public decimal Amount { get; set; }

        public AccountingEntry(AccountingEntryType accName, decimal amount)
        {
            AccName = accName;
            Amount = amount;
        }
    }
}
