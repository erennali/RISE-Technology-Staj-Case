using Library.Application.Abstractions.Repositories;
using Library.Application.Abstractions.Services;
using Library.Application.DTOs;
using Library.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.Application.Services;

public class LibrarianService : ILibrarianService
{
    private readonly ILibrarianRepository _repo;

    public LibrarianService(ILibrarianRepository repo)
    {
        _repo = repo;
    }

    public async Task<LibrarianResponseDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var l = await _repo.GetByIdAsync(id, ct);
        return l == null ? null : Map(l);
    }

    public async Task<PagedResult<LibrarianResponseDto>> GetListAsync(int page, int pageSize, string? query, string? role, string? status, CancellationToken ct = default)
    {
        var (items, total) = await _repo.SearchAsync(page, pageSize, query, role, status, ct);
        return new PagedResult<LibrarianResponseDto>(items.Select(Map).ToList(), total, page, pageSize);
    }

    public async Task<LibrarianResponseDto> CreateAsync(CreateLibrarianRequest request, CancellationToken ct = default)
    {
        var entity = new Librarian
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            EmployeeNumber = request.EmployeeNumber,
            PhoneNumber = request.PhoneNumber,
            Role = request.Role,
            Status = Library.Domain.Enums.LibrarianStatus.Active,
            HireDate = request.HireDate,
            Department = request.Department,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        var created = await _repo.CreateAsync(entity, ct);
        return Map(created);
    }

    public async Task<LibrarianResponseDto> UpdateAsync(int id, UpdateLibrarianRequest request, CancellationToken ct = default)
    {
        var existing = await _repo.GetByIdAsync(id, ct) ?? throw new KeyNotFoundException();
        existing.FirstName = request.FirstName ?? existing.FirstName;
        existing.LastName = request.LastName ?? existing.LastName;
        existing.Email = request.Email ?? existing.Email;
        existing.PhoneNumber = request.PhoneNumber ?? existing.PhoneNumber;
        existing.Role = request.Role;
        existing.Department = request.Department ?? existing.Department;
        existing.UpdatedAt = DateTime.UtcNow;
        var updated = await _repo.UpdateAsync(existing, ct);
        return Map(updated);
    }

    public Task DeleteAsync(int id, CancellationToken ct = default) => _repo.DeleteAsync(id, ct);

    public async Task ActivateAsync(int id, CancellationToken ct = default)
    {
        var existing = await _repo.GetByIdAsync(id, ct) ?? throw new KeyNotFoundException();
        existing.Status = Library.Domain.Enums.LibrarianStatus.Active;
        existing.UpdatedAt = DateTime.UtcNow;
        await _repo.UpdateAsync(existing, ct);
    }

    public async Task DeactivateAsync(int id, CancellationToken ct = default)
    {
        var existing = await _repo.GetByIdAsync(id, ct) ?? throw new KeyNotFoundException();
        existing.Status = Library.Domain.Enums.LibrarianStatus.Inactive;
        existing.UpdatedAt = DateTime.UtcNow;
        await _repo.UpdateAsync(existing, ct);
    }

    public async Task<LibrarianResponseDto> ChangeRoleAsync(int id, ChangeLibrarianRoleRequest request, CancellationToken ct = default)
    {
        var existing = await _repo.GetByIdAsync(id, ct) ?? throw new KeyNotFoundException();
        existing.Role = request.NewRole;
        existing.UpdatedAt = DateTime.UtcNow;
        var updated = await _repo.UpdateAsync(existing, ct);
        return Map(updated);
    }

    public async Task<LibrarianStatsDto> GetStatsAsync(CancellationToken ct = default)
    {
        // Basic stats from repository data
        var (items, _) = await _repo.SearchAsync(1, 1_000_000, null, null, null, ct);
        var total = items.Count;
        var active = items.Count(l => l.Status == Library.Domain.Enums.LibrarianStatus.Active);
        var inactive = total - active;
        var roleDist = items.GroupBy(l => l.Role).ToDictionary(g => g.Key, g => g.Count());
        return new LibrarianStatsDto(total, active, inactive, roleDist, 0, 0, 0);
    }

    public Task<PagedResult<LibrarianActivityDto>> GetActivityAsync(int id, int page, int pageSize, DateTime? fromDate, DateTime? toDate, CancellationToken ct = default)
        => Task.FromResult(new PagedResult<LibrarianActivityDto>(new List<LibrarianActivityDto>(), 0, page, pageSize));

    private static LibrarianResponseDto Map(Librarian l)
        => new LibrarianResponseDto(
            l.Id,
            l.EmployeeNumber,
            l.FirstName,
            l.LastName,
            l.Email,
            l.PhoneNumber,
            l.Role,
            l.Status,
            l.HireDate,
            l.Department,
            l.CreatedAt,
            l.UpdatedAt
        );
}


