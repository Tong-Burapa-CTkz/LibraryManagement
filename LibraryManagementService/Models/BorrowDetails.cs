namespace LibraryManagementService.models;

public class BorrowDetails
{
    public int Id { get; set; }

    public int BorrowTransactionId { get; set; }
    public BorrowTransactions BorrowTransaction { get; set; } = null!;

    public int BookId { get; set; }
    public Book Book { get; set; } = null!;

    public DateTime? ReturnedAt { get; set; }

    public string Status { get; set; } = "Borrowed";
}