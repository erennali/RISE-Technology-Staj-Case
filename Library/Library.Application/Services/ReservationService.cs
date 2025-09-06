using Library.Application.Abstractions.Services;
using Library.Application.DTOs;

namespace Library.Application.Services;

public class ReservationService : IReservationService
{
    public Task<ReservationResponseDto> CreateAsync(CreateReservationRequest request, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var dto = new ReservationResponseDto(
            Id: 0,
            ReservationNumber: Guid.NewGuid().ToString("N").Substring(0, 10).ToUpperInvariant(),
            BookId: request.BookId,
            BookTitle: string.Empty,
            MemberId: request.MemberId,
            MemberName: string.Empty,
            ReservationDate: now,
            ExpiryDate: now.AddDays(7),
            NotifiedDate: null,
            Status: Library.Domain.Enums.ReservationStatus.Active,
            Priority: request.Priority,
            Notes: request.Notes,
            FulfilledDate: null,
            ProcessedByLibrarianId: null,
            ProcessedByLibrarianName: null,
            CreatedAt: now,
            UpdatedAt: now
        );
        return Task.FromResult(dto);
    }

    public Task CancelAsync(CancelReservationRequest request, CancellationToken ct = default)
    {
        return Task.CompletedTask;
    }

    public Task<ReservationResponseDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return Task.FromResult<ReservationResponseDto?>(null);
    }

    public Task<PagedResult<ReservationResponseDto>> GetByMemberAsync(int memberId, int page, int pageSize, CancellationToken ct = default)
    {
        return Task.FromResult(new PagedResult<ReservationResponseDto>(new List<ReservationResponseDto>(), 0, page, pageSize));
    }

    public Task<PagedResult<ReservationResponseDto>> GetByBookAsync(int bookId, int page, int pageSize, CancellationToken ct = default)
    {
        return Task.FromResult(new PagedResult<ReservationResponseDto>(new List<ReservationResponseDto>(), 0, page, pageSize));
    }

    public Task<PagedResult<ReservationResponseDto>> GetActiveAsync(int page, int pageSize, CancellationToken ct = default)
    {
        return Task.FromResult(new PagedResult<ReservationResponseDto>(new List<ReservationResponseDto>(), 0, page, pageSize));
    }

    public Task<PagedResult<ReservationResponseDto>> GetExpiredAsync(int page, int pageSize, CancellationToken ct = default)
    {
        return Task.FromResult(new PagedResult<ReservationResponseDto>(new List<ReservationResponseDto>(), 0, page, pageSize));
    }

    public Task FulfillAsync(int id, CancellationToken ct = default)
    {
        return Task.CompletedTask;
    }
}


