using Library.Domain.Entities;

namespace Library.Application.Abstractions.Repositories;

public interface ITransactionRepository
{
    Task<Transaction?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Transaction> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, string? search, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Transaction> Items, int TotalCount)> GetByMemberAsync(int memberId, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Transaction> Items, int TotalCount)> GetByBookAsync(int bookId, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Transaction> Items, int TotalCount)> GetOverdueAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Transaction> Items, int TotalCount)> GetActiveAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Transaction> Items, int TotalCount)> GetAllAsync(int page, int pageSize, string? search, string? status, DateTime? fromDate, DateTime? toDate, CancellationToken cancellationToken = default);
    Task<Transaction> CreateAsync(Transaction transaction, CancellationToken cancellationToken = default);
    Task<Transaction> UpdateAsync(Transaction transaction, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
    Task<int> CountOverdueAsync(CancellationToken cancellationToken = default);
    Task<decimal> GetTotalFinesAsync(CancellationToken cancellationToken = default);

    // Additional methods for member dashboard
    Task<(IReadOnlyList<Transaction> Items, int TotalCount)> GetActiveByMemberAsync(int memberId, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Transaction> Items, int TotalCount)> GetReturnedByMemberAsync(int memberId, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<int> GetReturnedCountByMemberAsync(int memberId, CancellationToken cancellationToken = default);

    // Concurrency and validation methods
    Task<bool> HasOverdueBooksAsync(int memberId, CancellationToken cancellationToken = default);
}

