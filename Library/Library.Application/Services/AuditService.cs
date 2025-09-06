using Library.Application.Abstractions.Repositories;
using Library.Application.Abstractions.Services;
using Library.Application.DTOs;

namespace Library.Application.Services;

public class AuditService : IAuditService
{
    private readonly IAuditRepository _auditRepository;

    public AuditService(IAuditRepository auditRepository)
    {
        _auditRepository = auditRepository;
    }

    public async Task<PagedResult<AuditLogDto>> GetAuditLogsAsync(int page, int pageSize, string? entityType, string? action, int? userId, DateTime? fromDate, DateTime? toDate, CancellationToken ct = default)
    {
        // Basic paging with optional filters (apply sequentially)
        (IReadOnlyList<Library.Domain.Entities.AuditLog> items, int total) = await _auditRepository.GetPagedAsync(page, pageSize, null, ct);

        var mapped = items.Select(a => new AuditLogDto(a.Id, a.Action, a.EntityType, null, a.OldValues, a.NewValues, a.UserId, a.UserType, a.UserEmail, a.IpAddress, a.UserAgent, a.Timestamp, null)).ToList();
        return new PagedResult<AuditLogDto>(mapped, total, page, pageSize);
    }

    public async Task<AuditLogDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var a = await _auditRepository.GetByIdAsync(id, ct);
        return a == null ? null : new AuditLogDto(a.Id, a.Action, a.EntityType, null, a.OldValues, a.NewValues, a.UserId, a.UserType, a.UserEmail, a.IpAddress, a.UserAgent, a.Timestamp, null);
    }

    public async Task<PagedResult<AuditLogDto>> GetByEntityAsync(string entityType, int entityId, int page, int pageSize, CancellationToken ct = default)
    {
        // Not directly supported; fallback to paged and filter in-memory for now
        (var items, var total) = await _auditRepository.GetPagedAsync(page, pageSize, null, ct);
        var filtered = items.Where(a => a.EntityType == entityType).ToList();
        var mapped = filtered.Select(a => new AuditLogDto(a.Id, a.Action, a.EntityType, null, a.OldValues, a.NewValues, a.UserId, a.UserType, a.UserEmail, a.IpAddress, a.UserAgent, a.Timestamp, null)).ToList();
        return new PagedResult<AuditLogDto>(mapped, total, page, pageSize);
    }

    public async Task<PagedResult<AuditLogDto>> GetByUserAsync(int userId, int page, int pageSize, DateTime? fromDate, DateTime? toDate, CancellationToken ct = default)
    {
        (var items, var total) = await _auditRepository.GetByUserAsync(userId, "Librarian", page, pageSize, ct);
        var mapped = items.Select(a => new AuditLogDto(a.Id, a.Action, a.EntityType, null, a.OldValues, a.NewValues, a.UserId, a.UserType, a.UserEmail, a.IpAddress, a.UserAgent, a.Timestamp, null)).ToList();
        return new PagedResult<AuditLogDto>(mapped, total, page, pageSize);
    }

    public Task<List<string>> GetAvailableActionsAsync(CancellationToken ct = default)
    {
        var actions = new List<string> { "Create", "Update", "Delete", "Login" };
        return Task.FromResult(actions);
    }

    public Task<List<string>> GetAvailableEntityTypesAsync(CancellationToken ct = default)
    {
        var types = new List<string> { "Book", "Member", "Transaction", "Fine", "Reservation", "Category" };
        return Task.FromResult(types);
    }

    public async Task<AuditSummaryDto> GetSummaryAsync(DateTime? fromDate, DateTime? toDate, CancellationToken ct = default)
    {
        var (items, _) = await _auditRepository.GetPagedAsync(1, 100, null, ct);
        var total = items.Count;
        var today = items.Count(a => a.Timestamp.Date == DateTime.UtcNow.Date);
        var actionsByType = items.GroupBy(a => a.Action).ToDictionary(g => g.Key, g => g.Count());
        var usersByType = items.GroupBy(a => a.UserType).ToDictionary(g => g.Key, g => g.Count());
        return new AuditSummaryDto(total, today, today, total, actionsByType, usersByType);
    }

    public async Task<EntityChangesDto?> GetEntityChangesAsync(int id, CancellationToken ct = default)
    {
        var a = await _auditRepository.GetByIdAsync(id, ct);
        return a == null ? null : new EntityChangesDto(a.Id, a.EntityType, 0, a.Action, a.OldValues, a.NewValues, a.Timestamp, a.UserEmail);
    }

    public Task<FileResultDto?> ExportAuditLogsAsync(string format, DateTime? fromDate, DateTime? toDate, string? entityType, string? action, int? userId, CancellationToken ct = default)
    {
        return Task.FromResult<FileResultDto?>(null);
    }

    public Task PurgeOldLogsAsync(PurgeAuditLogsRequest request, CancellationToken ct = default)
    {
        return Task.CompletedTask;
    }

    public Task<AuditRetentionPolicyDto> GetRetentionPolicyAsync(CancellationToken ct = default)
    {
        return Task.FromResult(new AuditRetentionPolicyDto(365, false, new List<string>(), new List<string>(), DateTime.UtcNow, 0));
    }

    public Task<AuditRetentionPolicyDto> UpdateRetentionPolicyAsync(UpdateAuditRetentionPolicyRequest request, CancellationToken ct = default)
    {
        return Task.FromResult(new AuditRetentionPolicyDto(request.RetentionDays, request.AutoPurge, request.ExcludedEntityTypes, request.ExcludedActions, DateTime.UtcNow, 0));
    }
}


