using Library.Application.Abstractions.Services;
using Library.Domain.Entities;
using Library.Application.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Library.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MembersController : ControllerBase
{
    private readonly IMemberService _memberService;

    public MembersController(IMemberService memberService)
    {
        _memberService = memberService;
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Assistant,Librarian,Member")]
    public async Task<ActionResult<Member>> GetById(int id, CancellationToken ct)
    {
        var member = await _memberService.GetAsync(id, ct);
        if (member == null)
            return NotFound();

        return Ok(member);
    }

    [HttpGet]
    [Authorize(Roles = "Assistant,Librarian,Member")]
    public async Task<ActionResult<PagedResult<Member>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null, CancellationToken ct = default)
    {
        try
        {
            Console.WriteLine($"MembersController.GetAll called - page: {page}, pageSize: {pageSize}, search: {search}");
            Console.WriteLine($"User claims: {string.Join(", ", User.Claims.Select(c => $"{c.Type}: {c.Value}"))}");

            var (items, totalCount) = await _memberService.SearchAsync(page, pageSize, search, ct);

            Console.WriteLine($"MembersController.GetAll result - items count: {items.Count}, totalCount: {totalCount}");

            var result = new PagedResult<Member>(items.ToList(), totalCount, page, pageSize);
            Console.WriteLine($"MembersController.GetAll final result - TotalCount: {result.TotalCount}, Items.Count: {result.Items.Count}");

            return Ok(result);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"MembersController.GetAll ERROR: {ex.Message}");
            Console.WriteLine($"MembersController.GetAll STACK TRACE: {ex.StackTrace}");
            return StatusCode(500, new { message = "Internal server error", details = ex.Message });
        }
    }

    [HttpGet("test")]
    [AllowAnonymous]
    public async Task<IActionResult> TestMembers()
    {
        try
        {
            Console.WriteLine("TestMembers endpoint called");

            // Check if there are any members in database
            var memberCount = await _memberService.SearchAsync(1, 1, null, default);
            var totalMembers = memberCount.TotalCount;

            Console.WriteLine($"Total members in database: {totalMembers}");

            return Ok(new
            {
                message = "Test successful",
                totalMembers = totalMembers,
                timestamp = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"TestMembers ERROR: {ex.Message}");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpPost]
    [Authorize(Roles = "Assistant,Librarian")]
    public async Task<ActionResult<Member>> Create([FromBody] Member member, CancellationToken ct)
    {
        var createdMember = await _memberService.CreateAsync(member, ct);
        return CreatedAtAction(nameof(GetById), new { id = createdMember.Id }, createdMember);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Assistant,Librarian")]
    public async Task<IActionResult> Update(int id, [FromBody] Member updatedMember, CancellationToken ct)
    {
        await _memberService.UpdateAsync(id, updatedMember, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Assistant,Librarian")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _memberService.DeleteAsync(id, ct);
        return NoContent();
    }

    [HttpPost("extend-membership/{id:int}")]
    [Authorize(Roles = "Assistant,Librarian")]
    public async Task<IActionResult> ExtendMembership(int id, [FromBody] ExtendMembershipRequest request, CancellationToken ct)
    {
        var member = await _memberService.GetAsync(id, ct);
        if (member == null)
            return NotFound();

        member.MembershipEndDate = request.NewEndDate;
        await _memberService.UpdateAsync(id, member, ct);
        return NoContent();
    }

    // Member-specific endpoints
    [HttpGet("dashboard")]
    [Authorize(Roles = "Assistant,Librarian,Member")]
    public async Task<ActionResult<MemberDashboardDto>> GetMemberDashboard(CancellationToken ct)
    {
        var memberId = GetCurrentUserId();
        if (memberId == null)
            return Unauthorized();

        var dashboard = await _memberService.GetMemberDashboardAsync(memberId.Value, ct);
        return Ok(dashboard);
    }

    [HttpGet("profile")]
    [Authorize(Roles = "Member")]
    public async Task<ActionResult<MemberProfileDto>> GetMemberProfile(CancellationToken ct)
    {
        var memberId = GetCurrentUserId();
        if (memberId == null)
            return Unauthorized();

        var profile = await _memberService.GetMemberProfileAsync(memberId.Value, ct);
        return Ok(profile);
    }

    [HttpPut("profile")]
    [Authorize(Roles = "Member")]
    public async Task<IActionResult> UpdateMemberProfile([FromBody] UpdateMemberProfileRequest request, CancellationToken ct)
    {
        var memberId = GetCurrentUserId();
        if (memberId == null)
            return Unauthorized();

        await _memberService.UpdateMemberProfileAsync(memberId.Value, request, ct);
        return NoContent();
    }

    [HttpGet("transactions")]
    [Authorize(Roles = "Member")]
    public async Task<ActionResult<MemberTransactionHistoryDto>> GetMemberTransactionHistory(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var memberId = GetCurrentUserId();
        if (memberId == null)
            return Unauthorized();

        var history = await _memberService.GetMemberTransactionHistoryAsync(memberId.Value, page, pageSize, ct);
        return Ok(history);
    }

    [HttpGet("reservations")]
    [Authorize(Roles = "Member")]
    public async Task<ActionResult<MemberReservationHistoryDto>> GetMemberReservationHistory(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var memberId = GetCurrentUserId();
        if (memberId == null)
            return Unauthorized();

        var history = await _memberService.GetMemberReservationHistoryAsync(memberId.Value, page, pageSize, ct);
        return Ok(history);
    }

    [HttpGet("fines")]
    [Authorize(Roles = "Member")]
    public async Task<ActionResult<MemberFineHistoryDto>> GetMemberFineHistory(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var memberId = GetCurrentUserId();
        if (memberId == null)
            return Unauthorized();

        var history = await _memberService.GetMemberFineHistoryAsync(memberId.Value, page, pageSize, ct);
        return Ok(history);
    }

    [HttpGet("reviews")]
    [Authorize(Roles = "Member")]
    public async Task<ActionResult<MemberReviewHistoryDto>> GetMemberReviewHistory(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var memberId = GetCurrentUserId();
        if (memberId == null)
            return Unauthorized();

        var history = await _memberService.GetMemberReviewHistoryAsync(memberId.Value, page, pageSize, ct);
        return Ok(history);
    }

    [HttpGet("settings")]
    [Authorize(Roles = "Member")]
    public async Task<ActionResult<MemberSettingsDto>> GetMemberSettings(CancellationToken ct)
    {
        var memberId = GetCurrentUserId();
        if (memberId == null)
            return Unauthorized();

        var settings = await _memberService.GetMemberSettingsAsync(memberId.Value, ct);
        return Ok(settings);
    }

    [HttpPut("settings")]
    [Authorize(Roles = "Member")]
    public async Task<IActionResult> UpdateMemberSettings([FromBody] UpdateMemberSettingsRequest request, CancellationToken ct)
    {
        var memberId = GetCurrentUserId();
        if (memberId == null)
            return Unauthorized();

        await _memberService.UpdateMemberSettingsAsync(memberId.Value, request, ct);
        return NoContent();
    }

    [HttpGet("can-borrow/{bookId:int}")]
    [Authorize(Roles = "Member")]
    public async Task<ActionResult<bool>> CanMemberBorrowBook(int bookId, CancellationToken ct)
    {
        var memberId = GetCurrentUserId();
        if (memberId == null)
            return Unauthorized();

        var canBorrow = await _memberService.CanMemberBorrowBookAsync(memberId.Value, bookId, ct);
        return Ok(canBorrow);
    }

    [HttpGet("can-reserve/{bookId:int}")]
    [Authorize(Roles = "Member")]
    public async Task<ActionResult<bool>> CanMemberReserveBook(int bookId, CancellationToken ct)
    {
        var memberId = GetCurrentUserId();
        if (memberId == null)
            return Unauthorized();

        var canReserve = await _memberService.CanMemberReserveBookAsync(memberId.Value, bookId, ct);
        return Ok(canReserve);
    }

    private int? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (int.TryParse(userIdClaim, out var userId))
        {
            return userId;
        }
        return null;
    }
}


