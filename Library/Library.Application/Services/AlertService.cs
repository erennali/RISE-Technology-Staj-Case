using Library.Application.Abstractions.Repositories;
using Library.Application.Abstractions.Services;
using Library.Application.DTOs;
using Library.Domain.Entities;

namespace Library.Application.Services;

public class AlertService : IAlertService
{
    private readonly IAlertRepository _repo;

    public AlertService(IAlertRepository repo)
    {
        _repo = repo;
    }

    public Task<MemberAlertsDto> GetMyAlertsAsync(CancellationToken ct = default)
    {
        return Task.FromResult(new MemberAlertsDto(0, string.Empty, 0, 0, 0, 0, new List<AlertItemDto>()));
    }

    public async Task<OverdueAlertsDto> GetOverdueAlertsAsync(CancellationToken ct = default)
    {
        var (items, _) = await _repo.GetByTypeAsync("Overdue", 1, 100, ct);
        return new OverdueAlertsDto(items.Count, 0, new List<OverdueAlertDto>());
    }

    public async Task<FineAlertsDto> GetFineAlertsAsync(CancellationToken ct = default)
    {
        var (items, _) = await _repo.GetByTypeAsync("Fine", 1, 100, ct);
        return new FineAlertsDto(items.Count, 0, new List<FineAlertDto>());
    }

    public async Task<ReservationAlertsDto> GetReservationAlertsAsync(CancellationToken ct = default)
    {
        var (items, _) = await _repo.GetByTypeAsync("Reservation", 1, 100, ct);
        return new ReservationAlertsDto(items.Count, 0, new List<ReservationAlertDto>());
    }

    public async Task<MembershipAlertsDto> GetMembershipAlertsAsync(CancellationToken ct = default)
    {
        var (items, _) = await _repo.GetByTypeAsync("Membership", 1, 100, ct);
        return new MembershipAlertsDto(0, items.Count, new List<MembershipAlertDto>());
    }

    public async Task<AlertsSummaryDto> GetAlertsSummaryAsync(CancellationToken ct = default)
    {
        var active = await _repo.CountActiveAlertsAsync(ct);
        return new AlertsSummaryDto(active, 0, 0, 0, 0, 0);
    }

    public Task DismissAlertAsync(int alertId, CancellationToken ct = default)
    {
        return _repo.DeleteAsync(alertId, ct);
    }

    public async Task DismissAllAlertsAsync(CancellationToken ct = default)
    {
        // Simplified: no bulk route in repo, skip for now
        await Task.CompletedTask;
    }

    public Task<AlertSettingsDto> GetAlertSettingsAsync(CancellationToken ct = default)
    {
        return Task.FromResult(new AlertSettingsDto(false, false, false, new List<string>(), new Dictionary<string, string>()));
    }

    public Task<AlertSettingsDto> UpdateAlertSettingsAsync(UpdateAlertSettingsRequest request, CancellationToken ct = default)
    {
        return Task.FromResult(new AlertSettingsDto(request.EnableEmailNotifications ?? false, request.EnableSmsNotifications ?? false, request.EnablePushNotifications ?? false, request.AlertTypes ?? new List<string>(), request.SeverityColors ?? new Dictionary<string, string>()));
    }
}


