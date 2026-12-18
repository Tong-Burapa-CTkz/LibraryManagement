namespace LibraryManagementService.services;

using Microsoft.AspNetCore.Identity;
using dtos;

public interface IAuthService
{
    Task<IdentityResult> Register (AuthenDto.RegisterRequest request);
    Task<AuthenDto.AuthResponse?> Login (AuthenDto.LoginRequest request);
}