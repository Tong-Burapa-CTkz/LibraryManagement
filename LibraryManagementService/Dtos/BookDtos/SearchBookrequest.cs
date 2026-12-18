namespace LibraryManagementService.dtos.BookDtos;

public class SearchBooksRequest
{
    public string? Title { get; set; }
    public string? Author { get; set; }
    public string? ISBN { get; set; }
    public string? Category { get; set; }
    public bool? IsAvailable { get; set; }

    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;

    public string SortBy { get; set; } = "Title";
    public bool SortDescending { get; set; } = false;
}