namespace LibraryManagementService.dtos.BorrowDtos;

public class BorrowBookResponse
{
    public string Message { get; set; } = string.Empty;
    public int TransactionId { get; set; }
    public DateTime BorrowedAt { get; set; }
    public DateTime DueDate { get; set; }
    public List<string> BookNames { get; set; } = new();
}