namespace LibraryManagementService.controllers;

using System.Security.Claims;
using Asp.Versioning;
using dtos.BorrowDtos;
using models;
using services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class BorrowController : ControllerBase
{
    private readonly IBorrowBookService _borrowService;
    private readonly UserManager<AppUser> _userManager;
    private readonly ILogger<BorrowController> _logger;

    public BorrowController(
        IBorrowBookService borrowService,
        UserManager<AppUser> userManager,
        ILogger<BorrowController> logger)
    {
        _borrowService = borrowService;
        _userManager = userManager;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> BorrowBooks(
        BorrowBookRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null)
            return Unauthorized();

        try
        {
            var result = await _borrowService.BorrowBooksAsync(
                request.BookIds,
                userId);

            if (result == null)
                return NotFound(new
                {
                    Message = "One or more books were not found."
                });

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }
    
    [HttpPut("details/return")]
    public async Task<IActionResult> ReturnBooks(
        ReturnBooksRequest request)
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (userId == null)
            return Unauthorized();

        try
        {
            var result = await _borrowService.ReturnBooksAsync(
                request.BorrowDetailIds,
                userId);

            if (result == null)
                return NotFound(new
                {
                    Message = "One or more borrow details were not found."
                });

            return Ok(result);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    [HttpGet("my-borrows")]
    public async Task<IActionResult> GetMyBorrows()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null)
            return Unauthorized();

        var result = await _borrowService.GetUserBorrowsAsync(userId);

        return Ok(result);
    }

    [HttpGet("{transactionId}")]
    public async Task<IActionResult> GetById(int transactionId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null)
            return Unauthorized();

        var result = await _borrowService.GetByIdAsync(
            transactionId,
            userId);

        if (result == null)
            return NotFound(new
            {
                Message = "Borrow transaction not found."
            });

        return Ok(result);
    }
}