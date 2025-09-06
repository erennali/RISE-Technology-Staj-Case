using Library.Domain.Entities;
using Library.Application.DTOs;

namespace Library.Application.Abstractions.Services;

public interface IMemberService
{
    Task<Member?> GetAsync(int id, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Member> Items, int TotalCount)> SearchAsync(int page, int pageSize, string? search, CancellationToken cancellationToken = default);
    Task<Member> CreateAsync(Member member, CancellationToken cancellationToken = default);
    Task<Member> UpdateAsync(int id, Member updated, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);

    // Member-specific methods
    Task<MemberDashboardDto> GetMemberDashboardAsync(int memberId, CancellationToken cancellationToken = default);
    Task<MemberProfileDto> GetMemberProfileAsync(int memberId, CancellationToken cancellationToken = default);
    Task UpdateMemberProfileAsync(int memberId, UpdateMemberProfileRequest request, CancellationToken cancellationToken = default);
    Task<MemberTransactionHistoryDto> GetMemberTransactionHistoryAsync(int memberId, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<MemberReservationHistoryDto> GetMemberReservationHistoryAsync(int memberId, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<MemberFineHistoryDto> GetMemberFineHistoryAsync(int memberId, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<MemberReviewHistoryDto> GetMemberReviewHistoryAsync(int memberId, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<MemberSettingsDto> GetMemberSettingsAsync(int memberId, CancellationToken cancellationToken = default);
    Task UpdateMemberSettingsAsync(int memberId, UpdateMemberSettingsRequest request, CancellationToken cancellationToken = default);
    Task<bool> CanMemberBorrowBookAsync(int memberId, int bookId, CancellationToken cancellationToken = default);
    Task<bool> CanMemberReserveBookAsync(int memberId, int bookId, CancellationToken cancellationToken = default);
}


