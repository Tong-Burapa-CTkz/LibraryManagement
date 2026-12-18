namespace LibraryManagementService.dtos.BookDtos;

public class GetBooksRequest
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}