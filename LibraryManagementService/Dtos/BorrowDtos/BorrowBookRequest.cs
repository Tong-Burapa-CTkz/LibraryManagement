using System.ComponentModel.DataAnnotations;

namespace LibraryManagementService.dtos.BorrowDtos;

public class BorrowBookRequest
{
    [Required]
    [MinLength(1, ErrorMessage = "At least one book is required.")]
    public List<int> BookIds { get; set; } = new();
}