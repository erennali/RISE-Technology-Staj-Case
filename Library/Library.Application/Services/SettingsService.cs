using Library.Application.Abstractions.Repositories;
using Library.Application.Abstractions.Services;
using Library.Application.DTOs;
using Library.Domain.Entities;

namespace Library.Application.Services;

public class SettingsService : ISettingsService
{
    private readonly ISettingsRepository _repo;

    public SettingsService(ISettingsRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<SettingResponseDto>> GetAllAsync(CancellationToken ct = default)
    {
        var list = await _repo.GetAllAsync(ct);
        return list.Select(Map).ToList();
    }

    public async Task<SettingResponseDto?> GetByKeyAsync(string key, CancellationToken ct = default)
    {
        var s = await _repo.GetByNameAsync(key, ct);
        return s == null ? null : Map(s);
    }

    public async Task<SettingResponseDto> UpdateAsync(string key, UpdateSettingRequest request, CancellationToken ct = default)
    {
        var s = await _repo.GetByNameAsync(key, ct) ?? new LibrarySettings { Key = key, Value = string.Empty, UpdatedAt = DateTime.UtcNow };
        s.Value = request.Value;
        s.Description = request.Description;
        s.UpdatedAt = DateTime.UtcNow;
        var updated = s.Id == 0 ? await _repo.CreateAsync(s, ct) : await _repo.UpdateAsync(s, ct);
        return Map(updated);
    }

    public async Task<List<SettingResponseDto>> UpdateBulkAsync(UpdateBulkSettingsRequest request, CancellationToken ct = default)
    {
        var result = new List<SettingResponseDto>();
        foreach (var (key, val) in request.Settings)
        {
            result.Add(await UpdateAsync(key, val, ct));
        }
        return result;
    }

    public async Task DeleteAsync(string key, CancellationToken ct = default)
    {
        var s = await _repo.GetByNameAsync(key, ct);
        if (s != null)
        {
            await _repo.DeleteAsync(s.Id, ct);
        }
    }

    public async Task<LibrarySettingsDto> GetLibrarySettingsAsync(CancellationToken ct = default)
    {
        var name = (await GetString("library.name", "", ct)) ?? string.Empty;
        var address = (await GetString("library.address", "", ct)) ?? string.Empty;
        var phone = (await GetString("library.phone", "", ct)) ?? string.Empty;
        var email = (await GetString("library.email", "", ct)) ?? string.Empty;
        var website = (await GetString("library.website", "", ct)) ?? string.Empty;
        var currency = (await GetString("library.currency", "USD", ct)) ?? "USD";
        var maxBooks = await GetInt("library.maxBooksPerMember", 5, ct);
        var loanDays = await GetInt("library.defaultLoanDays", 14, ct);
        var maxRenewals = await GetInt("library.maxRenewals", 2, ct);
        var dailyFine = await GetDecimal("library.dailyFineAmount", 1m, ct);
        var maxFine = await GetInt("library.maxFineLimit", 100, ct);
        var allowReservations = await GetBool("library.allowReservations", true, ct);
        var reservationExpiryDays = await GetInt("library.reservationExpiryDays", 3, ct);
        var requireReviewApproval = await GetBool("library.requireReviewApproval", true, ct);
        return new LibrarySettingsDto(name, address, phone, email, website, currency, maxBooks, loanDays, maxRenewals, dailyFine, maxFine, allowReservations, reservationExpiryDays, requireReviewApproval);
    }

    public async Task<LibrarySettingsDto> UpdateLibrarySettingsAsync(UpdateLibrarySettingsRequest request, CancellationToken ct = default)
    {
        await Set("library.name", request.LibraryName, ct);
        await Set("library.address", request.LibraryAddress, ct);
        await Set("library.phone", request.LibraryPhone, ct);
        await Set("library.email", request.LibraryEmail, ct);
        await Set("library.website", request.LibraryWebsite, ct);
        await Set("library.currency", request.Currency, ct);
        await Set("library.maxBooksPerMember", request.MaxBooksPerMember.ToString(), ct);
        await Set("library.defaultLoanDays", request.DefaultLoanDays.ToString(), ct);
        await Set("library.maxRenewals", request.MaxRenewals.ToString(), ct);
        await Set("library.dailyFineAmount", request.DailyFineAmount.ToString(), ct);
        await Set("library.maxFineLimit", request.MaxFineLimit.ToString(), ct);
        await Set("library.allowReservations", request.AllowReservations.ToString(), ct);
        await Set("library.reservationExpiryDays", request.ReservationExpiryDays.ToString(), ct);
        await Set("library.requireReviewApproval", request.RequireReviewApproval.ToString(), ct);
        return await GetLibrarySettingsAsync(ct);
    }

    public async Task<FineSettingsDto> GetFineSettingsAsync(CancellationToken ct = default)
    {
        var daily = await GetDecimal("fine.dailyFineAmount", 1m, ct);
        var max = await GetInt("fine.maxFineLimit", 100, ct);
        var waiver = await GetBool("fine.allowFineWaiver", true, ct);
        var sendRem = await GetBool("fine.sendFineReminders", true, ct);
        var freq = await GetInt("fine.reminderFrequencyDays", 7, ct);
        var block = await GetBool("fine.blockMembershipOnMaxFine", true, ct);
        var fineTypesCsv = await GetString("fine.fineTypes", string.Empty, ct);
        var fineTypes = string.IsNullOrWhiteSpace(fineTypesCsv) ? new List<string>() : fineTypesCsv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
        return new FineSettingsDto(daily, max, waiver, sendRem, freq, block, fineTypes);
    }

    public async Task<FineSettingsDto> UpdateFineSettingsAsync(UpdateFineSettingsRequest request, CancellationToken ct = default)
    {
        await Set("fine.dailyFineAmount", request.DailyFineAmount.ToString(), ct);
        await Set("fine.maxFineLimit", request.MaxFineLimit.ToString(), ct);
        await Set("fine.allowFineWaiver", request.AllowFineWaiver.ToString(), ct);
        await Set("fine.sendFineReminders", request.SendFineReminders.ToString(), ct);
        await Set("fine.reminderFrequencyDays", request.ReminderFrequencyDays.ToString(), ct);
        await Set("fine.blockMembershipOnMaxFine", request.BlockMembershipOnMaxFine.ToString(), ct);
        await Set("fine.fineTypes", string.Join(',', request.FineTypes ?? new List<string>()), ct);
        return await GetFineSettingsAsync(ct);
    }

    public async Task<NotificationSettingsDto> GetNotificationSettingsAsync(CancellationToken ct = default)
    {
        var email = await GetBool("notify.emailNotifications", true, ct);
        var push = await GetBool("notify.pushNotifications", true, ct);
        var sms = await GetBool("notify.smsNotifications", false, ct);
        var overdue = await GetBool("notify.overdueReminders", true, ct);
        var fine = await GetBool("notify.fineReminders", true, ct);
        var reservation = await GetBool("notify.reservationReminders", true, ct);
        var membership = await GetBool("notify.membershipReminders", true, ct);
        var freq = await GetInt("notify.reminderFrequencyDays", 7, ct);
        var host = await GetString("notify.smtp.host", null, ct);
        var port = await GetNullableInt("notify.smtp.port", null, ct);
        var user = await GetString("notify.smtp.username", null, ct);
        var pass = await GetString("notify.smtp.password", null, ct);
        var useSsl = await GetBool("notify.smtp.useSSL", false, ct);
        return new NotificationSettingsDto(email, push, sms, overdue, fine, reservation, membership, freq, host, port, user, pass, useSsl);
    }

    public async Task<NotificationSettingsDto> UpdateNotificationSettingsAsync(UpdateNotificationSettingsRequest request, CancellationToken ct = default)
    {
        await Set("notify.emailNotifications", request.EmailNotifications.ToString(), ct);
        await Set("notify.pushNotifications", request.PushNotifications.ToString(), ct);
        await Set("notify.smsNotifications", request.SMSNotifications.ToString(), ct);
        await Set("notify.overdueReminders", request.OverdueReminders.ToString(), ct);
        await Set("notify.fineReminders", request.FineReminders.ToString(), ct);
        await Set("notify.reservationReminders", request.ReservationReminders.ToString(), ct);
        await Set("notify.membershipReminders", request.MembershipReminders.ToString(), ct);
        await Set("notify.reminderFrequencyDays", request.ReminderFrequencyDays.ToString(), ct);
        await Set("notify.smtp.host", request.SMTPHost ?? string.Empty, ct);
        await Set("notify.smtp.port", (request.SMTPPort?.ToString()) ?? string.Empty, ct);
        await Set("notify.smtp.username", request.SMTPUsername ?? string.Empty, ct);
        await Set("notify.smtp.password", request.SMTPPassword ?? string.Empty, ct);
        await Set("notify.smtp.useSSL", request.SMTPUseSSL.ToString(), ct);
        return await GetNotificationSettingsAsync(ct);
    }

    public async Task<SettingResponseDto> ResetToDefaultAsync(string key, CancellationToken ct = default)
    {
        var current = await _repo.GetByNameAsync(key, ct);
        if (current != null)
        {
            current.Value = string.Empty;
            current.Description = null;
            current.UpdatedAt = DateTime.UtcNow;
            var saved = await _repo.UpdateAsync(current, ct);
            return Map(saved);
        }
        var created = await _repo.CreateAsync(new LibrarySettings { Key = key, Value = string.Empty, UpdatedAt = DateTime.UtcNow }, ct);
        return Map(created);
    }

    public async Task ResetAllToDefaultsAsync(CancellationToken ct = default)
    {
        var all = await _repo.GetAllAsync(ct);
        foreach (var s in all)
        {
            s.Value = string.Empty;
            s.Description = null;
            s.UpdatedAt = DateTime.UtcNow;
            await _repo.UpdateAsync(s, ct);
        }
    }

    private static SettingResponseDto Map(LibrarySettings s)
        => new SettingResponseDto(s.Id, s.Key, s.Value ?? string.Empty, s.Description, s.UpdatedAt, null, null);

    private async Task<string?> GetString(string key, string? defaultValue, CancellationToken ct)
    {
        var s = await _repo.GetByNameAsync(key, ct);
        return s?.Value ?? defaultValue;
    }

    private async Task<int> GetInt(string key, int defaultValue, CancellationToken ct)
    {
        var s = await _repo.GetByNameAsync(key, ct);
        return int.TryParse(s?.Value, out var v) ? v : defaultValue;
    }

    private async Task<int?> GetNullableInt(string key, int? defaultValue, CancellationToken ct)
    {
        var s = await _repo.GetByNameAsync(key, ct);
        if (s == null || string.IsNullOrWhiteSpace(s.Value)) return defaultValue;
        return int.TryParse(s.Value, out var v) ? v : defaultValue;
    }

    private async Task<decimal> GetDecimal(string key, decimal defaultValue, CancellationToken ct)
    {
        var s = await _repo.GetByNameAsync(key, ct);
        return decimal.TryParse(s?.Value, out var v) ? v : defaultValue;
    }

    private async Task<bool> GetBool(string key, bool defaultValue, CancellationToken ct)
    {
        var s = await _repo.GetByNameAsync(key, ct);
        return bool.TryParse(s?.Value, out var v) ? v : defaultValue;
    }

    private async Task Set(string key, string value, CancellationToken ct)
    {
        var s = await _repo.GetByNameAsync(key, ct);
        if (s == null)
        {
            s = new LibrarySettings { Key = key, Value = value, UpdatedAt = DateTime.UtcNow };
            await _repo.CreateAsync(s, ct);
        }
        else
        {
            s.Value = value;
            s.UpdatedAt = DateTime.UtcNow;
            await _repo.UpdateAsync(s, ct);
        }
    }
}


