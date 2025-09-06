using Microsoft.AspNetCore.Mvc;
using Library.Application.Abstractions.Services;
using Library.Application.DTOs;
using FluentValidation;
using Library.Application.Validation;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Library.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly ITransactionService _transactionService;
    private readonly IValidator<BorrowBookRequest> _borrowValidator;
    private readonly IValidator<ReturnBookRequest> _returnValidator;
    private readonly IValidator<RenewBookRequest> _renewValidator;

    public TransactionsController(
        ITransactionService transactionService,
        IValidator<BorrowBookRequest> borrowValidator,
        IValidator<ReturnBookRequest> returnValidator,
        IValidator<RenewBookRequest> renewValidator)
    {
        _transactionService = transactionService;
        _borrowValidator = borrowValidator;
        _returnValidator = returnValidator;
        _renewValidator = renewValidator;
    }

    [HttpPost("borrow")]
    [Authorize(Roles = "Assistant,Librarian,Member")]
    public async Task<ActionResult<TransactionResponseDto>> BorrowBook([FromBody] BorrowBookRequest request, CancellationToken ct)
    {
        var validationResult = await _borrowValidator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return BadRequest(new ValidationProblemDetails(validationResult.ToDictionary()));

        try
        {
            // Validate user permissions
            var (currentUserId, userType, roles) = GetCurrentUser();

            if (userType == "Member" && currentUserId != request.MemberId)
            {
                return BadRequest(new { message = "Members can only borrow books for themselves" });
            }

            // For librarians, allow borrowing on behalf of members (no additional validation needed)

            var result = await _transactionService.BorrowBookAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    [HttpPost("return")]
    [Authorize(Roles = "Assistant,Librarian,Member")]
    public async Task<ActionResult<TransactionResponseDto>> ReturnBook([FromBody] ReturnBookRequest request, CancellationToken ct)
    {
        var validationResult = await _returnValidator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return BadRequest(new ValidationProblemDetails(validationResult.ToDictionary()));

        try
        {
            var result = await _transactionService.ReturnBookAsync(request, ct);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
    }

    [HttpPost("renew")]
    [Authorize(Roles = "Assistant,Librarian,Member")]
    public async Task<ActionResult<TransactionResponseDto>> RenewBook([FromBody] RenewBookRequest request, CancellationToken ct)
    {
        var validationResult = await _renewValidator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return BadRequest(new ValidationProblemDetails(validationResult.ToDictionary()));

        try
        {
            var result = await _transactionService.RenewBookAsync(request, ct);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Assistant,Librarian,Member")]
    public async Task<ActionResult<TransactionResponseDto>> GetById(int id, CancellationToken ct)
    {
        var transaction = await _transactionService.GetByIdAsync(id, ct);
        if (transaction == null)
            return NotFound();

        return Ok(transaction);
    }

    [HttpGet("member/{memberId:int}")]
    [Authorize(Roles = "Assistant,Librarian,Member")]
    public async Task<ActionResult<PagedResult<TransactionResponseDto>>> GetByMember(
        int memberId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await _transactionService.GetByMemberAsync(memberId, page, pageSize, ct);
        return Ok(result);
    }

    [HttpGet("book/{bookId:int}")]
    [Authorize(Roles = "Assistant,Librarian,Member")]
    public async Task<ActionResult<PagedResult<TransactionResponseDto>>> GetByBook(
        int bookId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await _transactionService.GetByBookAsync(bookId, page, pageSize, ct);
        return Ok(result);
    }

    [HttpGet("overdue")]
    [Authorize(Roles = "Assistant,Librarian")]
    public async Task<ActionResult<PagedResult<TransactionResponseDto>>> GetOverdue(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await _transactionService.GetOverdueAsync(page, pageSize, ct);
        return Ok(result);
    }

    [HttpGet("active")]
    [Authorize(Roles = "Assistant,Librarian")]
    public async Task<ActionResult<PagedResult<TransactionResponseDto>>> GetActive(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await _transactionService.GetActiveAsync(page, pageSize, ct);
        return Ok(result);
    }

    [HttpGet("all")]
    [Authorize(Roles = "Assistant,Librarian")]
    public async Task<ActionResult<PagedResult<TransactionResponseDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null,
        [FromQuery] string? status = null,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null,
        CancellationToken ct = default)
    {
        var result = await _transactionService.GetAllAsync(page, pageSize, search, status, fromDate, toDate, ct);
        return Ok(result);
    }

    private (int UserId, string UserType, List<string> Roles) GetCurrentUser()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var userTypeClaim = User.FindFirst("UserType")?.Value;
        var roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

        if (!int.TryParse(userIdClaim, out var userId) || string.IsNullOrEmpty(userTypeClaim))
        {
            throw new UnauthorizedAccessException("Invalid user claims");
        }

        return (userId, userTypeClaim, roles);
    }
}

