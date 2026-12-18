namespace LibraryManagementService.models;

public class BorrowTransactions
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public AppUser User { get; set; } = null!;
    public DateTime BorrowedAt { get; set; }
    public DateTime DueDate { get; set; }
    public string Status { get; set; } = "Borrowed";
    public List<BorrowDetails> BorrowDetails { get; set; } = new();
}