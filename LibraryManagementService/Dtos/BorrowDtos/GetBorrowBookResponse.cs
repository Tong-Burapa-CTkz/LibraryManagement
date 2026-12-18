namespace LibraryManagementService.dtos.BorrowDtos;

public class GetBorrowBookResponse
{
    public int TransactionId { get; set; }
    public int BorrowDetailId { get; set; }

    public int BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;

    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;

    public DateTime BorrowedAt { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnedAt { get; set; }

    public string Status { get; set; } = string.Empty;
}