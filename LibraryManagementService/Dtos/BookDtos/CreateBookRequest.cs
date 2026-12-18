namespace LibraryManagementService.dtos.BookDtos;

using System.ComponentModel.DataAnnotations;

public class CreateBookRequest
{
    [Required]
    [MaxLength(20)]
    public string ISBN { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Author { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Publisher { get; set; } = string.Empty;

    [Range(1, 2100)]
    public int PublicationYear { get; set; }

    [Required]
    [MaxLength(100)]
    public string Category { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string ShelfLocation { get; set; } = string.Empty;

    [Range(1, 10000)]
    public int TotalCopies { get; set; }
}