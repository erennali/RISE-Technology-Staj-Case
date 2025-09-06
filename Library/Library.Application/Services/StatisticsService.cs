using Library.Application.Abstractions.Repositories;
using Library.Application.Abstractions.Services;
using Library.Application.DTOs;

namespace Library.Application.Services;

public class StatisticsService : IStatisticsService
{
    private readonly IStatisticsRepository _statisticsRepository;

    public StatisticsService(IStatisticsRepository statisticsRepository)
    {
        _statisticsRepository = statisticsRepository;
    }

    public async Task<StatisticsOverviewDto> GetOverviewAsync(CancellationToken ct = default)
    {
        var to = DateTime.UtcNow;
        var from = to.AddMonths(-1);

        var bookStats = await _statisticsRepository.GetBookStatisticsAsync(from, to, ct);
        var memberStats = await _statisticsRepository.GetMemberStatisticsAsync(from, to, ct);
        var txnStats = await _statisticsRepository.GetTransactionStatisticsAsync(from, to, ct);
        var fineStats = await _statisticsRepository.GetFineStatisticsAsync(from, to, ct);

        // Category overview (counts by name)
        var categoryStats = await _statisticsRepository.GetCategoryStatisticsAsync(from, to, ct);

        return new StatisticsOverviewDto(
            TotalBooks: bookStats.TotalBooks,
            TotalMembers: memberStats.TotalMembers,
            TotalTransactions: txnStats.TotalTransactions,
            OverdueItems: txnStats.OverdueTransactions,
            TotalFines: fineStats.TotalFines,
            ActiveReservations: 0,
            BooksByCategory: categoryStats.BooksByCategory,
            MembersByType: memberStats.MembersByType
        );
    }

    public async Task<CirculationStatisticsDto> GetCirculationStatisticsAsync(DateTime? fromDate, DateTime? toDate, string? period, CancellationToken ct = default)
    {
        var to = toDate ?? DateTime.UtcNow;
        var from = fromDate ?? to.AddMonths(-1);
        var txnStats = await _statisticsRepository.GetTransactionStatisticsAsync(from, to, ct);
        return new CirculationStatisticsDto(
            FromDate: from,
            ToDate: to,
            TotalCheckouts: txnStats.BorrowedThisPeriod,
            TotalReturns: txnStats.ReturnedThisPeriod,
            TotalRenewals: 0,
            TotalOverdue: txnStats.OverdueTransactions,
            TotalFines: 0,
            AverageBorrowDuration: txnStats.AverageBorrowDuration,
            DailyStats: new List<DailyCirculationDto>()
        );
    }

    public async Task<BookStatisticsDto> GetBookStatisticsAsync(DateTime? fromDate, DateTime? toDate, CancellationToken ct = default)
    {
        var to = toDate ?? DateTime.UtcNow;
        var from = fromDate ?? to.AddMonths(-1);
        var bookStats = await _statisticsRepository.GetBookStatisticsAsync(from, to, ct);
        var categoryStats = await _statisticsRepository.GetCategoryStatisticsAsync(from, to, ct);
        return new BookStatisticsDto(
            FromDate: from,
            ToDate: to,
            TotalBooks: bookStats.TotalBooks,
            AvailableBooks: bookStats.AvailableBooks,
            CheckedOutBooks: bookStats.BorrowedBooks,
            ReservedBooks: bookStats.ReservedBooks,
            OverdueBooks: bookStats.OverdueBooks,
            AverageRating: 0,
            TotalReviews: 0,
            CategoryStats: categoryStats.BooksByCategory.Select(kvp => new CategoryBookStatsDto(0, kvp.Key, kvp.Value, categoryStats.TransactionsByCategory.GetValueOrDefault(kvp.Key, 0), categoryStats.AverageRatingByCategory.GetValueOrDefault(kvp.Key, 0))).ToList(),
            LanguageStats: new List<LanguageBookStatsDto>()
        );
    }

    public async Task<MemberStatisticsDto> GetMemberStatisticsAsync(DateTime? fromDate, DateTime? toDate, CancellationToken ct = default)
    {
        var to = toDate ?? DateTime.UtcNow;
        var from = fromDate ?? to.AddMonths(-1);
        var memberStats = await _statisticsRepository.GetMemberStatisticsAsync(from, to, ct);
        return new MemberStatisticsDto(
            FromDate: from,
            ToDate: to,
            TotalMembers: memberStats.TotalMembers,
            ActiveMembers: memberStats.ActiveMembers,
            NewMembers: memberStats.NewMembersThisPeriod,
            ExpiredMemberships: memberStats.ExpiredMemberships,
            MembersWithOverdue: 0,
            MembersWithFines: 0,
            AverageBooksPerMember: 0,
            MembershipTypeStats: memberStats.MembersByType.Select(kvp => new MembershipTypeStatsDto(kvp.Key, kvp.Value, 0, 0)).ToList(),
            AgeGroupStats: new List<AgeGroupStatsDto>()
        );
    }

    public async Task<FineStatisticsDto> GetFineStatisticsAsync(DateTime? fromDate, DateTime? toDate, CancellationToken ct = default)
    {
        var to = toDate ?? DateTime.UtcNow;
        var from = fromDate ?? to.AddMonths(-1);
        var fines = await _statisticsRepository.GetFineStatisticsAsync(from, to, ct);
        return new FineStatisticsDto(
            FromDate: from,
            ToDate: to,
            TotalFines: fines.TotalFineRecords,
            PendingFines: fines.UnpaidFineRecords,
            PaidFines: fines.PaidFineRecords,
            WaivedFines: 0,
            TotalAmount: fines.TotalFines,
            PendingAmount: fines.OutstandingFines,
            PaidAmount: fines.CollectedFines,
            WaivedAmount: 0,
            AverageFineAmount: fines.TotalFineRecords > 0 ? (double)(fines.TotalFines / fines.TotalFineRecords) : 0,
            FineTypeStats: new List<FineTypeStatsDto>(),
            MonthlyStats: new List<MonthlyFineStatsDto>()
        );
    }

    public async Task<CategoryStatisticsDto> GetCategoryStatisticsAsync(DateTime? fromDate, DateTime? toDate, CancellationToken ct = default)
    {
        var to = toDate ?? DateTime.UtcNow;
        var from = fromDate ?? to.AddMonths(-1);
        var stats = await _statisticsRepository.GetCategoryStatisticsAsync(from, to, ct);
        return new CategoryStatisticsDto(
            FromDate: from,
            ToDate: to,
            TotalCategories: stats.BooksByCategory.Count,
            ActiveCategories: stats.BooksByCategory.Count,
            BooksPerCategory: stats.BooksByCategory,
            CheckoutsPerCategory: stats.TransactionsByCategory,
            AverageRatingPerCategory: stats.AverageRatingByCategory,
            TopCategories: stats.BooksByCategory.Select((kvp) => new CategorySummaryDto(0, kvp.Key, null, kvp.Value, stats.TransactionsByCategory.GetValueOrDefault(kvp.Key, 0), stats.AverageRatingByCategory.GetValueOrDefault(kvp.Key, 0))).ToList()
        );
    }

    public async Task<LibrarianStatisticsDto> GetLibrarianStatisticsAsync(DateTime? fromDate, DateTime? toDate, CancellationToken ct = default)
    {
        var to = toDate ?? DateTime.UtcNow;
        var from = fromDate ?? to.AddMonths(-1);
        // Not tracked in repository; return baseline numbers
        return new LibrarianStatisticsDto(from, to, 0, 0, 0, 0, 0, new Dictionary<string, int>(), new List<LibrarianPerformanceDto>());
    }

    public async Task<TrendsStatisticsDto> GetTrendsAsync(string metric, int days, string? groupBy, CancellationToken ct = default)
    {
        var year = DateTime.UtcNow.Year;
        var trends = await _statisticsRepository.GetMonthlyTrendsAsync(year, ct);
        var series = trends.Select(t => new TrendDataDto(new DateTime(t.Year, t.Month, 1), new Dictionary<string, decimal>
        {
            { "borrowed", t.BooksBorrowed },
            { "returned", t.BooksReturned },
            { "newMembers", t.NewMembers },
            { "fines", t.FinesCollected }
        })).ToList();
        return new TrendsStatisticsDto($"{year}", series, new Dictionary<string, List<decimal>>());
    }

    public Task<ComparisonStatisticsDto> GetComparisonAsync(DateTime period1Start, DateTime period1End, DateTime period2Start, DateTime period2End, string metric, CancellationToken ct = default)
    {
        // Baseline comparison
        return Task.FromResult(new ComparisonStatisticsDto(period1Start, period1End, period2Start, period2End, metric, 0, 0, 0, 0, "equal"));
    }

    public async Task<List<TopBookStatisticsDto>> GetTopBooksAsync(int topCount, DateTime? fromDate, DateTime? toDate, string? category, CancellationToken ct = default)
    {
        var to = toDate ?? DateTime.UtcNow;
        var from = fromDate ?? to.AddMonths(-1);
        var items = await _statisticsRepository.GetPopularBooksAsync(topCount, from, to, ct);
        return items.Select(b => new TopBookStatisticsDto(b.BookId, b.Title, b.Author, b.BorrowCount, b.ReservationCount, b.AverageRating, b.ReviewCount, null)).ToList();
    }

    public Task<List<TopMemberStatisticsDto>> GetTopMembersAsync(int topCount, DateTime? fromDate, DateTime? toDate, string? membershipType, CancellationToken ct = default)
    {
        return Task.FromResult(new List<TopMemberStatisticsDto>());
    }

    public Task<OverdueAnalysisDto> GetOverdueAnalysisAsync(DateTime? fromDate, DateTime? toDate, CancellationToken ct = default)
    {
        return Task.FromResult(new OverdueAnalysisDto(fromDate, toDate, 0, 0, 0, 0, new List<OverduePatternDto>(), new List<MemberOverdueDto>()));
    }

    public Task<FineAnalysisDto> GetFineAnalysisAsync(DateTime? fromDate, DateTime? toDate, CancellationToken ct = default)
    {
        return Task.FromResult(new FineAnalysisDto(fromDate, toDate, 0, 0, 0, new List<FinePatternDto>(), new List<MemberFineDto>()));
    }

    public Task<FileResultDto?> ExportStatisticsAsync(string format, DateTime? fromDate, DateTime? toDate, string? type, CancellationToken ct = default)
    {
        return Task.FromResult<FileResultDto?>(null);
    }
}


