using Library.Application.Abstractions.Services;
using Library.Domain.Entities;
using Library.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Library.API.DTOs;

namespace Library.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Assistant,Librarian,Member")]
    public async Task<ActionResult<Book>> GetById(int id, CancellationToken ct)
    {
        var book = await _bookService.GetAsync(id, ct);
        if (book == null)
            return NotFound();

        return Ok(book);
    }

    [HttpGet]
    [Authorize(Roles = "Assistant,Librarian,Member")]
    public async Task<ActionResult<object>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null, [FromQuery] int? categoryId = null, CancellationToken ct = default)
    {
        var result = await _bookService.SearchAsync(page, pageSize, search, categoryId, ct);
        return Ok(new { items = result.Items, totalCount = result.TotalCount });
    }

    [HttpPost]
    [Authorize(Roles = "Assistant,Librarian")]
    public async Task<ActionResult<Book>> Create([FromBody] CreateBookRequest request, CancellationToken ct)
    {
        try
        {
            Console.WriteLine($"BooksController.Create - Request data: {System.Text.Json.JsonSerializer.Serialize(request)}");

            var book = new Book
            {
                ISBN = request.ISBN,
                Title = request.Title,
                Author = request.Author,
                Publisher = request.Publisher,
                PublicationDate = request.PublicationDate,
                Description = request.Description,
                CategoryId = request.CategoryId,
                TotalCopies = request.TotalCopies,
                AvailableCopies = request.AvailableCopies,
                Language = request.Language,
                PageCount = request.PageCount,
                ImageUrl = request.ImageUrl,
                Price = request.Price,
                Status = (BookStatus)request.Status,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var createdBook = await _bookService.CreateAsync(book, ct);
            Console.WriteLine($"BooksController.Create - Created book ID: {createdBook.Id}");
            return CreatedAtAction(nameof(GetById), new { id = createdBook.Id }, createdBook);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"BooksController.Create - Error: {ex.Message}");
            Console.WriteLine($"BooksController.Create - StackTrace: {ex.StackTrace}");
            throw;
        }
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Assistant,Librarian")]
    public async Task<IActionResult> Update(int id, [FromBody] Book updatedBook, CancellationToken ct)
    {
        await _bookService.UpdateAsync(id, updatedBook, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Assistant,Librarian")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _bookService.DeleteAsync(id, ct);
        return NoContent();
    }
}

