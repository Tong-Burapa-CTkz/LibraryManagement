namespace LibraryManagementService.controllers;

using Asp.Versioning;
using dtos;
using models;
using services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IAuthService _authService;

    public AuthController(
        UserManager<AppUser> userManager,
        IAuthService authService)
    {
        _userManager = userManager;
        _authService = authService;
    }
    

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(
        [FromBody] AuthenDto.RegisterRequest request)
    {
        var result = await _authService.Register(request);

        if (!result.Succeeded)
        {
            return BadRequest(new
            {
                Message = "Registration failed.",
                Errors = result.Errors.Select(e => e.Description)
            });
        }

        return Ok(new
        {
            Message = "Registration successful."
        });
    }


    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(
        [FromBody] AuthenDto.LoginRequest request)
    {
        var response = await _authService.Login(request);

        if (response == null)
            return Unauthorized("Invalid credentials.");

        return Ok(response);
    }
}