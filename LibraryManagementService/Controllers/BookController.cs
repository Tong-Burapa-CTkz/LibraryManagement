namespace LibraryManagementService.controllers;

using Asp.Versioning;
using dtos;
using services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using dtos.BookDtos;

[ApiController]
[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/[controller]")]
public class BookController : ControllerBase
{
    private readonly IBookService _bookService;

    public BookController(IBookService bookService)
    {
        _bookService = bookService;
    }
    
    [Authorize]
    [HttpPost("bulk")]
    public async Task<IActionResult> GetAll(GetBooksRequest request)
    {
        var books = await _bookService.GetAll(request);

        return Ok(books);
    }

    [Authorize]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var book = await _bookService.GetById(id);

        if (book == null)
            return NotFound("Book not found.");

        return Ok(book);
    }
    
    [Authorize(Policy = "ModeratorOrAdmin")]
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] List<CreateBookRequest> requests)
    {
        try
        {
            var result = await _bookService.Create(requests);
            return Created("", result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }
    
    [Authorize(Policy = "ModeratorOrAdmin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateBookRequest request)
    {
        try
        {
            var book = await _bookService.Update(id, request);

            if (book == null)
                return NotFound("Book not found.");

            return Ok(book);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    // DELETE: api/books/1
    [Authorize(Policy = "ModeratorOrAdmin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _bookService.Delete(id);

        if (result == null)
            return NotFound("Book not found.");

        return Ok(result);
    }
    
    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] SearchBooksRequest request)
    {
        var result = await _bookService.Search(request);
        return Ok(result);
    }
    
    [Authorize(Roles = "Admin,Moderator")]
    [HttpGet("deleted")]
    public async Task<IActionResult> GetDeletedBooks()
    {
        var result = await _bookService.GetDeletedBooks();
        return Ok(result);
    }

    [Authorize(Policy = "ModeratorOrAdmin")]
    [HttpPut("{id:int}/restore")]
    public async Task<IActionResult> Restore(int id)
    {
        var result = await _bookService.Restore(id);

        if (result == null)
            return NotFound("Deleted book not found.");

        return Ok(result);
    }
}