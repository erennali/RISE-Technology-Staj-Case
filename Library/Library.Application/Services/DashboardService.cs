using Library.Application.Abstractions.Repositories;
using Library.Application.Abstractions.Services;
using Library.Application.DTOs;
using Library.Domain.Entities;
using Library.Domain.Enums;

namespace Library.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IBookRepository _bookRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly IReservationRepository _reservationRepository;
    private readonly IFineRepository _fineRepository;
    private readonly ICategoryRepository _categoryRepository;

    public DashboardService(
        IBookRepository bookRepository,
        IMemberRepository memberRepository,
        ITransactionRepository transactionRepository,
        IReservationRepository reservationRepository,
        IFineRepository fineRepository,
        ICategoryRepository categoryRepository)
    {
        _bookRepository = bookRepository;
        _memberRepository = memberRepository;
        _transactionRepository = transactionRepository;
        _reservationRepository = reservationRepository;
        _fineRepository = fineRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<DashboardOverviewDto> GetOverviewAsync(CancellationToken ct = default)
    {
        // Get basic counts
        var totalBooks = await _bookRepository.CountAsync(null, null, ct);
        var availableBooks = totalBooks; // Mock data for now - would need to query available books
        var overdueBooks = await _transactionRepository.CountOverdueAsync(ct);
        var borrowedBooks = totalBooks - availableBooks; // Mock calculation

        var totalMembers = await _memberRepository.CountAsync(null, ct);
        var activeMembers = totalMembers; // Mock data for now
        var totalTransactions = (await _transactionRepository.GetPagedAsync(1, 1, null, ct)).TotalCount;
        var overdueTransactions = overdueBooks;

        var totalFines = await _fineRepository.GetTotalFinesByMemberAsync(0, ct); // Get total fines
        var activeReservations = (await _reservationRepository.GetPagedAsync(1, 1, null, ct)).TotalCount;

        // Get recent activities (mock data for now)
        var recentActivities = new List<RecentActivityDto>
        {
            new RecentActivityDto(1, "checkout", "Book 'Clean Code' checked out by John Doe", "John Doe", DateTime.UtcNow.AddMinutes(-5), "completed"),
            new RecentActivityDto(2, "return", "Book 'The Pragmatic Programmer' returned by Jane Smith", "Jane Smith", DateTime.UtcNow.AddMinutes(-10), "completed"),
            new RecentActivityDto(3, "reservation", "Book 'Design Patterns' reserved by Bob Johnson", "Bob Johnson", DateTime.UtcNow.AddMinutes(-15), "pending")
        };

        // Quick actions
        var quickActions = new List<QuickActionDto>
        {
            new QuickActionDto("Add Book", "Add a new book to the library", "add-book", "plus", true),
            new QuickActionDto("Register Member", "Register a new library member", "register-member", "user-plus", true),
            new QuickActionDto("View Reports", "Generate library reports", "reports", "chart-bar", true),
            new QuickActionDto("Check Overdue", "View overdue books and fines", "overdue", "exclamation-triangle", true)
        };

        return new DashboardOverviewDto(
            totalBooks,
            availableBooks,
            borrowedBooks,
            overdueBooks,
            totalMembers,
            activeMembers,
            totalTransactions,
            overdueTransactions,
            totalFines,
            activeReservations,
            recentActivities,
            quickActions
        );
    }

    public async Task<CirculationStatsDto> GetCirculationStatsAsync(DateTime? fromDate, DateTime? toDate, CancellationToken ct = default)
    {
        fromDate ??= DateTime.UtcNow.AddDays(-30);
        toDate ??= DateTime.UtcNow;

        // Mock data for now - would need to implement proper date filtering in repositories
        var totalCheckouts = 150;
        var totalReturns = 140;
        var totalRenewals = 25;
        var totalOverdue = await _transactionRepository.CountOverdueAsync(ct);
        var totalFines = 150.75m; // Mock data

        var averageLoanDuration = 14.5; // Mock data

        // Generate daily stats (mock data for now)
        var dailyStats = new List<DailyCirculationDto>();
        for (var date = fromDate.Value; date <= toDate.Value; date = date.AddDays(1))
        {
            dailyStats.Add(new DailyCirculationDto(
                date,
                10, // Mock checkouts
                8,  // Mock returns
                2,  // Mock renewals
                1   // Mock overdue
            ));
        }

        return new CirculationStatsDto(
            fromDate,
            toDate,
            totalCheckouts,
            totalReturns,
            totalRenewals,
            totalOverdue,
            totalFines,
            averageLoanDuration,
            dailyStats
        );
    }

    public async Task<OverdueSummaryDto> GetOverdueSummaryAsync(CancellationToken ct = default)
    {
        var totalOverdueBooks = await _transactionRepository.CountOverdueAsync(ct);
        var overdueTransactions = await _transactionRepository.GetOverdueAsync(1, 1000, ct);
        var totalOverdueMembers = overdueTransactions.Items.Select(t => t.MemberId).Distinct().Count();
        var totalFines = await _fineRepository.CountUnpaidFinesAsync(ct) * 5.50m; // Mock calculation
        var criticalOverdueCount = overdueTransactions.Items.Count(t => (DateTime.UtcNow - t.DueDate).TotalDays > 30);

        // Top overdue items
        var topOverdueItems = overdueTransactions.Items
            .OrderByDescending(t => (DateTime.UtcNow - t.DueDate).TotalDays)
            .Take(10)
            .Select(t => new OverdueItemDto(
                t.BookId,
                t.Book?.Title ?? "Unknown Book",
                t.MemberId,
                t.Member?.FirstName + " " + t.Member?.LastName ?? "Unknown Member",
                (int)(DateTime.UtcNow - t.DueDate).TotalDays,
                5.50m // Mock fine amount
            ))
            .ToList();

        return new OverdueSummaryDto(
            totalOverdueBooks,
            totalOverdueMembers,
            totalFines,
            criticalOverdueCount,
            topOverdueItems
        );
    }

    public async Task<OverallFineSummaryDto> GetFineSummaryAsync(CancellationToken ct = default)
    {
        var pendingFines = await _fineRepository.CountUnpaidFinesAsync(ct);
        var paidFines = 85; // Mock data
        var waivedFines = 12; // Mock data

        var pendingAmount = await _fineRepository.GetTotalFinesByMemberAsync(0, ct);
        var paidAmount = 425.50m; // Mock data
        var waivedAmount = 66.00m; // Mock data

        return new OverallFineSummaryDto(
            pendingFines + paidFines + waivedFines,
            pendingFines,
            paidFines,
            pendingAmount + paidAmount + waivedAmount,
            pendingAmount,
            paidAmount,
            (pendingAmount + paidAmount + waivedAmount) / Math.Max(pendingFines + paidFines + waivedFines, 1)
        );
    }

    public async Task<MemberActivitySummaryDto> GetMemberActivityAsync(DateTime? fromDate, DateTime? toDate, CancellationToken ct = default)
    {
        var totalMembers = await _memberRepository.CountAsync(null, ct);
        var activeMembers = totalMembers; // Mock data
        var newMembersThisMonth = 25; // Mock data
        var expiredMemberships = 8; // Mock data

        // Top active members (mock data for now)
        var topActiveMembers = new List<MemberActivityDto>
        {
            new MemberActivityDto(1, "John Doe", 25, 2, 15.50m, DateTime.UtcNow.AddDays(-1)),
            new MemberActivityDto(2, "Jane Smith", 20, 1, 8.75m, DateTime.UtcNow.AddDays(-2)),
            new MemberActivityDto(3, "Bob Johnson", 18, 0, 0m, DateTime.UtcNow.AddDays(-3))
        };

        var membersByType = new Dictionary<string, int>
        {
            ["Regular"] = 150,
            ["Premium"] = 75,
            ["Student"] = 100
        };

        return new MemberActivitySummaryDto(
            totalMembers,
            activeMembers,
            newMembersThisMonth,
            expiredMemberships,
            topActiveMembers,
            membersByType
        );
    }

    public async Task<BookPopularitySummaryDto> GetBookPopularityAsync(int topCount, DateTime? fromDate, DateTime? toDate, CancellationToken ct = default)
    {
        var totalBooks = await _bookRepository.CountAsync(null, null, ct);
        var newBooksThisMonth = 15; // Mock data

        // Top popular books (mock data for now)
        var topPopularBooks = new List<BookPopularityDto>
        {
            new BookPopularityDto(1, "Clean Code", "Robert C. Martin", 45, 12, 4.5, 28),
            new BookPopularityDto(2, "The Pragmatic Programmer", "Andrew Hunt", 38, 8, 4.7, 22),
            new BookPopularityDto(3, "Design Patterns", "Gang of Four", 32, 15, 4.3, 19)
        };

        var booksByCategory = new Dictionary<string, int>
        {
            ["Technology"] = 120,
            ["Fiction"] = 85,
            ["Science"] = 65,
            ["History"] = 45
        };

        return new BookPopularitySummaryDto(
            totalBooks,
            topPopularBooks.Count,
            newBooksThisMonth,
            topPopularBooks,
            booksByCategory
        );
    }

    public async Task<CategoryStatsDto> GetCategoryStatsAsync(CancellationToken ct = default)
    {
        var totalCategories = await _categoryRepository.CountAsync(null, null, ct);
        var activeCategories = totalCategories; // Mock data

        // Books per category
        var categories = await _categoryRepository.GetPagedAsync(1, 1000, null, null, ct);
        var booksPerCategory = new Dictionary<string, int>();
        var checkoutsPerCategory = new Dictionary<string, int>();

        foreach (var category in categories)
        {
            var bookCount = await _bookRepository.CountAsync(null, category.Id, ct);
            booksPerCategory[category.Name] = bookCount;
            checkoutsPerCategory[category.Name] = 0; // Mock data for now
        }

        // Top categories
        var topCategories = categories
            .OrderByDescending(c => booksPerCategory[c.Name])
            .Take(5)
            .Select(c => new CategorySummaryDto(
                c.Id,
                c.Name,
                c.Description,
                booksPerCategory[c.Name],
                0, // Mock checkout count
                0  // Mock average rating
            ))
            .ToList();

        return new CategoryStatsDto(
            totalCategories,
            activeCategories,
            booksPerCategory,
            checkoutsPerCategory,
            topCategories
        );
    }

    public async Task<LibrarianActivitySummaryDto> GetLibrarianActivityAsync(DateTime? fromDate, DateTime? toDate, CancellationToken ct = default)
    {
        // Mock data for now
        return new LibrarianActivitySummaryDto(
            5, // Total librarians
            4, // Active librarians
            150, // Total transactions processed
            new List<LibrarianActivityDto>(), // Top performers
            new Dictionary<string, int> { ["Senior"] = 2, ["Junior"] = 2, ["Trainee"] = 1 }
        );
    }

    public async Task<PagedResult<RecentTransactionDto>> GetRecentTransactionsAsync(int page, int pageSize, CancellationToken ct = default)
    {
        var transactions = await _transactionRepository.GetPagedAsync(page, pageSize, null, ct);
        var recentTransactions = transactions.Items
            .Select(t => new RecentTransactionDto(
                t.Id,
                $"TXN-{t.Id:D6}",
                t.Book?.Title ?? "Unknown Book",
                t.Member?.FirstName + " " + t.Member?.LastName ?? "Unknown Member",
                t.Type.ToString(),
                t.CreatedAt,
                t.Status.ToString()
            ))
            .ToList();

        return new PagedResult<RecentTransactionDto>(
            recentTransactions,
            page,
            pageSize,
            transactions.TotalCount
        );
    }

    public async Task<PagedResult<RecentReservationDto>> GetRecentReservationsAsync(int page, int pageSize, CancellationToken ct = default)
    {
        var reservations = await _reservationRepository.GetPagedAsync(page, pageSize, null, ct);
        var recentReservations = reservations.Items
            .Select(r => new RecentReservationDto(
                r.Id,
                $"RSV-{r.Id:D6}",
                r.Book?.Title ?? "Unknown Book",
                r.Member?.FirstName + " " + r.Member?.LastName ?? "Unknown Member",
                r.CreatedAt,
                r.ExpiryDate,
                r.Status.ToString()
            ))
            .ToList();

        return new PagedResult<RecentReservationDto>(
            recentReservations,
            page,
            pageSize,
            reservations.TotalCount
        );
    }

    public async Task<SystemHealthDto> GetSystemHealthAsync(CancellationToken ct = default)
    {
        // Mock health data
        return new SystemHealthDto(
            "Healthy",
            "Healthy",
            "Healthy",
            "Healthy",
            DateTime.UtcNow,
            new List<HealthCheckDto>
            {
                new HealthCheckDto("Database", "Healthy", "Database connection is working", 25.5),
                new HealthCheckDto("Storage", "Healthy", "File storage is accessible", 12.3),
                new HealthCheckDto("Email", "Healthy", "Email service is operational", 8.7),
                new HealthCheckDto("Notifications", "Healthy", "Notification service is working", 15.2)
            }
        );
    }

    public async Task<TrendsDto> GetTrendsAsync(string trendType, int days, string? groupBy, CancellationToken ct = default)
    {
        var fromDate = DateTime.UtcNow.AddDays(-days);
        var toDate = DateTime.UtcNow;

        // Generate mock trend data
        var trendData = new List<TrendDataDto>();
        for (var date = fromDate; date <= toDate; date = date.AddDays(1))
        {
            var value = trendType switch
            {
                "checkouts" => new Random().Next(10, 50),
                "returns" => new Random().Next(8, 45),
                "fines" => new Random().Next(0, 10),
                _ => new Random().Next(5, 30)
            };

            trendData.Add(new TrendDataDto(
                date,
                new Dictionary<string, decimal> { { trendType, value } }
            ));
        }

        return new TrendsDto(
            trendType,
            days,
            trendData,
            groupBy
        );
    }
}
