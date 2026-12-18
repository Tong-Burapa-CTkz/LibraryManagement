using System.ComponentModel.DataAnnotations;

namespace LibraryManagementService.dtos.BorrowDtos;

public class ReturnBooksRequest
{
    [Required]
    [MinLength(1, ErrorMessage = "At least one book is required.")]
    public List<int> BorrowDetailIds { get; set; } = new();
}