using Library.Application.Abstractions.Services;
using Library.Application.DTOs;

namespace Library.Application.Services;

public class NotificationService : INotificationService
{
    public Task<NotificationResponseDto> CreateAsync(CreateNotificationRequest request, CancellationToken ct = default)
    {
        var dto = new NotificationResponseDto(
            Id: 0,
            MemberId: request.MemberId,
            MemberName: string.Empty,
            Title: request.Title,
            Message: request.Message,
            Type: request.Type,
            Status: Library.Domain.Enums.NotificationStatus.Unread,
            CreatedAt: DateTime.UtcNow,
            ReadAt: null,
            RelatedEntityId: request.RelatedEntityId,
            RelatedEntityType: request.RelatedEntityType,
            IsEmailSent: false,
            EmailSentAt: null
        );
        return Task.FromResult(dto);
    }

    public Task<BulkNotificationResponseDto> SendBulkAsync(SendBulkNotificationRequest request, CancellationToken ct = default)
    {
        var dto = new BulkNotificationResponseDto(
            TotalSent: request.MemberIds.Count,
            SuccessCount: request.MemberIds.Count,
            FailureCount: 0,
            Errors: new List<string>()
        );
        return Task.FromResult(dto);
    }

    public Task<NotificationResponseDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return Task.FromResult<NotificationResponseDto?>(null);
    }

    public Task<PagedResult<NotificationResponseDto>> GetByMemberAsync(int memberId, int page, int pageSize, CancellationToken ct = default)
    {
        return Task.FromResult(new PagedResult<NotificationResponseDto>(new List<NotificationResponseDto>(), 0, page, pageSize));
    }

    public Task<PagedResult<NotificationResponseDto>> GetUnreadByMemberAsync(int memberId, int page, int pageSize, CancellationToken ct = default)
    {
        return Task.FromResult(new PagedResult<NotificationResponseDto>(new List<NotificationResponseDto>(), 0, page, pageSize));
    }

    public Task<PagedResult<NotificationResponseDto>> GetByTypeAsync(string type, int page, int pageSize, CancellationToken ct = default)
    {
        return Task.FromResult(new PagedResult<NotificationResponseDto>(new List<NotificationResponseDto>(), 0, page, pageSize));
    }

    public Task MarkAsReadAsync(int id, CancellationToken ct = default)
    {
        return Task.CompletedTask;
    }

    public Task MarkMultipleAsReadAsync(MarkNotificationsReadRequest request, CancellationToken ct = default)
    {
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id, CancellationToken ct = default)
    {
        return Task.CompletedTask;
    }

    public Task<NotificationStatsDto> GetMemberStatsAsync(int memberId, CancellationToken ct = default)
    {
        return Task.FromResult(new NotificationStatsDto(
            MemberId: memberId,
            MemberName: string.Empty,
            TotalNotifications: 0,
            UnreadCount: 0,
            ReadCount: 0,
            LastNotificationDate: null
        ));
    }

    public Task<PagedResult<NotificationResponseDto>> GetOverdueRemindersAsync(int page, int pageSize, CancellationToken ct = default)
    {
        return Task.FromResult(new PagedResult<NotificationResponseDto>(new List<NotificationResponseDto>(), 0, page, pageSize));
    }
}


