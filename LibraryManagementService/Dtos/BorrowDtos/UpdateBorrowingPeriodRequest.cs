using System.ComponentModel.DataAnnotations;

namespace LibraryManagementService.dtos.BorrowDtos;

public class UpdateBorrowingPeriodRequest
{
    [Required]
    [Range(1, 365, ErrorMessage = "Borrowing period must be between 1 and 365 days.")]
    public int BorrowingPeriodDays { get; set; }
}