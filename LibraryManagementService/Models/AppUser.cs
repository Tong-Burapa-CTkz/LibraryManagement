namespace LibraryManagementService.models;

using Microsoft.AspNetCore.Identity;

public class AppUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;

    public ICollection<BorrowTransactions> BorrowTransactionsCollection { get; set; } = new List<BorrowTransactions>();
    
    public int BorrowingPeriodDays { get; set; } = 7;
}