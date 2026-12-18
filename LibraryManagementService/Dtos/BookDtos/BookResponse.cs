namespace LibraryManagementService.dtos.BookDtos;

public class BookResponse
{
    public string Message { get; set; } = string.Empty;
    public List<string> BookNames { get; set; } = new();
}