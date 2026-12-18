namespace LibraryManagementService.services;

using dtos;
using models;
using Microsoft.AspNetCore.Identity;

public class AuthService : IAuthService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly JwtService _jwtService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        UserManager<AppUser> userManager,
        ILogger<AuthService> logger,
        JwtService jwtService)
    {
        _userManager = userManager;
        _jwtService = jwtService;
        _logger = logger;
    }

    public async Task<IdentityResult> Register(
        AuthenDto.RegisterRequest request)
    {
        _logger.LogInformation("Registration attempt started.");

        // Check existing user
        var existingUser = await _userManager.FindByEmailAsync(
            request.Email
        );

        if (existingUser != null)
        {
            _logger.LogWarning("Registration failed: email already exists.");

            return IdentityResult.Failed(
                new IdentityError
                {
                    Code = "DuplicateEmail",
                    Description = "Email already exists."
                }
            );
        }

        // Create user
        var user = new AppUser
        {
            UserName = request.Email,
            Email = request.Email,
            FullName = request.FullName
        };

        var result = await _userManager.CreateAsync(
            user,
            request.Password
        );

        if (!result.Succeeded)
        {
            _logger.LogWarning(
                "Registration failed. Errors: {Errors}",
                string.Join(", ", result.Errors.Select(e => e.Code))
            );

            return result;
        }

        var roleResult = await _userManager.AddToRoleAsync(
            user,
            "EndUser"
        );

        if (!roleResult.Succeeded)
        {
            _logger.LogError(
                "User created but role assignment failed. UserId: {UserId}. Errors: {Errors}",
                user.Id,
                string.Join(", ", roleResult.Errors.Select(e => e.Code))
            );

            await _userManager.DeleteAsync(user);

            return roleResult;
        }

        _logger.LogInformation(
            "Registration successful. UserId: {UserId}",
            user.Id
        );

        return IdentityResult.Success;
    }

    public async Task<AuthenDto.AuthResponse?> Login(
        AuthenDto.LoginRequest request)
    {
        _logger.LogInformation("Login attempt started.");

        // 1. Find user by email
        var user = await _userManager.FindByEmailAsync(
            request.Email
        );

        if (user == null)
        {
            _logger.LogWarning("Login failed: user not found.");
            return null;
        }

        // 2. Check password
        var isPasswordValid = await _userManager
            .CheckPasswordAsync(user, request.Password);

        if (!isPasswordValid)
        {
            _logger.LogWarning(
                "Login failed: invalid password. UserId: {UserId}",
                user.Id
            );

            return null;
        }

        if (await _userManager.IsLockedOutAsync(user))
        {
            _logger.LogWarning(
                "Login failed: account locked. UserId: {UserId}",
                user.Id
            );

            return null;
        }

        // 4. Generate JWT token
        var response = await _jwtService.GenerateToken(user);

        _logger.LogInformation(
            "Login successful. UserId: {UserId}",
            user.Id
        );

        return response;
    }
}
