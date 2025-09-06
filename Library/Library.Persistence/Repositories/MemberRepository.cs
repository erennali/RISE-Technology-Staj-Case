using Library.Application.Abstractions.Repositories;
using Library.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.Persistence.Repositories;

public class MemberRepository : IMemberRepository
{
    private readonly AppDbContext _dbContext;

    public MemberRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Member?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Members.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Member>> GetPagedAsync(int page, int pageSize, string? search, CancellationToken cancellationToken = default)
    {
        try
        {
            Console.WriteLine($"MemberRepository.GetPagedAsync called - page: {page}, pageSize: {pageSize}, search: {search}");

            IQueryable<Member> query = _dbContext.Members.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                query = query.Where(m => m.FirstName.Contains(s) || m.LastName.Contains(s) || m.Email.Contains(s) || m.MembershipNumber.Contains(s));
            }

            var result = await query.OrderBy(m => m.LastName).ThenBy(m => m.FirstName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            Console.WriteLine($"MemberRepository.GetPagedAsync result - count: {result.Count}");

            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"MemberRepository.GetPagedAsync ERROR: {ex.Message}");
            Console.WriteLine($"MemberRepository.GetPagedAsync STACK TRACE: {ex.StackTrace}");
            throw;
        }
    }

    public async Task<int> CountAsync(string? search, CancellationToken cancellationToken = default)
    {
        try
        {
            Console.WriteLine($"MemberRepository.CountAsync called - search: {search}");

            IQueryable<Member> query = _dbContext.Members.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                query = query.Where(m => m.FirstName.Contains(s) || m.LastName.Contains(s) || m.Email.Contains(s) || m.MembershipNumber.Contains(s));
            }

            var count = await query.CountAsync(cancellationToken);
            Console.WriteLine($"MemberRepository.CountAsync result - count: {count}");

            return count;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"MemberRepository.CountAsync ERROR: {ex.Message}");
            Console.WriteLine($"MemberRepository.CountAsync STACK TRACE: {ex.StackTrace}");
            throw;
        }
    }

    public async Task<Member?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Members
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Email == email, cancellationToken);
    }

    public async Task<Member?> GetByMembershipNumberAsync(string membershipNumber, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Members
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.MembershipNumber == membershipNumber, cancellationToken);
    }

    public async Task<Member> CreateAsync(Member member, CancellationToken cancellationToken = default)
    {
        _dbContext.Members.Add(member);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return member;
    }

    public async Task<Member> UpdateAsync(Member member, CancellationToken cancellationToken = default)
    {
        _dbContext.Members.Update(member);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return member;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var member = await GetByIdAsync(id, cancellationToken);
        if (member != null)
        {
            _dbContext.Members.Remove(member);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Members.AnyAsync(m => m.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Members.AnyAsync(m => m.Email == email, cancellationToken);
    }

    public async Task<bool> ExistsByMembershipNumberAsync(string membershipNumber, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Members.AnyAsync(m => m.MembershipNumber == membershipNumber, cancellationToken);
    }

    // Additional methods for member dashboard and analytics
    public async Task<IReadOnlyList<Member>> GetActiveMembersAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Members
            .AsNoTracking()
            .Where(m => m.Status == Domain.Enums.MemberStatus.Active)
            .OrderBy(m => m.LastName)
            .ThenBy(m => m.FirstName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Member>> GetExpiredMembersAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Members
            .AsNoTracking()
            .Where(m => m.Status == Domain.Enums.MemberStatus.Expired || m.MembershipEndDate < DateTime.UtcNow)
            .OrderBy(m => m.MembershipEndDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetActiveMembersCountAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Members
            .CountAsync(m => m.Status == Domain.Enums.MemberStatus.Active, cancellationToken);
    }

    public async Task<int> GetExpiredMembersCountAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Members
            .CountAsync(m =>
                m.Status == Domain.Enums.MemberStatus.Expired ||
                m.MembershipEndDate < DateTime.UtcNow, cancellationToken);
    }

    public async Task<Dictionary<string, int>> GetMembersByTypeAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Members
            .AsNoTracking()
            .GroupBy(m => m.MembershipType)
            .Select(g => new { Type = g.Key.ToString(), Count = g.Count() })
            .ToDictionaryAsync(x => x.Type, x => x.Count, cancellationToken);
    }
}


