using System.ComponentModel.DataAnnotations;

namespace LibraryManagementService.dtos;

public class AuthenDto
{
    public record RegisterRequest(
        [param: Required(ErrorMessage = "Full name is required.")]
        [param: MaxLength(100)]
        string FullName,

        [param: Required(ErrorMessage = "Email is required.")]
        [param: EmailAddress(ErrorMessage = "Invalid email format.")]
        string Email,

        [param: Required(ErrorMessage = "Password is required.")]
        [param: MinLength(12, ErrorMessage = "Password must be at least 12 characters.")]
        [param: RegularExpression(
            @"^(?=.*[a-zA-Z])(?=.*\d)(?=.*[^a-zA-Z0-9]).+$",
            ErrorMessage = "Password must contain at least one letter, one number, and one special character."
        )]
        string Password

    );

    public record LoginRequest(
        [param: Required(ErrorMessage = "Email is required.")]
        [param: EmailAddress(ErrorMessage = "Invalid email format.")]
        string Email,

        [param: Required(ErrorMessage = "Password is required.")]
        string Password
    );

    public record AuthResponse(
        string Token,
        DateTime ExpiresAt,
        string Email,
        IList<string> Roles
    );
}