using Library.Application.Abstractions.Repositories;
using Library.Application.Abstractions.Services;
using Library.Domain.Entities;
using Library.Domain.Enums;
using Library.Application.DTOs;

namespace Library.Application.Services;

public class MemberService : IMemberService
{
    private readonly IMemberRepository _repo;
    private readonly ITransactionRepository _transactionRepo;
    private readonly IReservationRepository _reservationRepo;
    private readonly IFineRepository _fineRepo;
    private readonly IReviewRepository _reviewRepo;
    private readonly INotificationRepository _notificationRepo;
    private readonly IBookRepository _bookRepo;
    private readonly IUnitOfWork _uow;

    public MemberService(
        IMemberRepository repo,
        ITransactionRepository transactionRepo,
        IReservationRepository reservationRepo,
        IFineRepository fineRepo,
        IReviewRepository reviewRepo,
        INotificationRepository notificationRepo,
        IBookRepository bookRepo,
        IUnitOfWork uow)
    {
        _repo = repo;
        _transactionRepo = transactionRepo;
        _reservationRepo = reservationRepo;
        _fineRepo = fineRepo;
        _reviewRepo = reviewRepo;
        _notificationRepo = notificationRepo;
        _bookRepo = bookRepo;
        _uow = uow;
    }

    public Task<Member?> GetAsync(int id, CancellationToken cancellationToken = default)
        => _repo.GetByIdAsync(id, cancellationToken);

    public async Task<(IReadOnlyList<Member> Items, int TotalCount)> SearchAsync(int page, int pageSize, string? search, CancellationToken cancellationToken = default)
    {
        try
        {
            Console.WriteLine($"MemberService.SearchAsync called - page: {page}, pageSize: {pageSize}, search: {search}");

                    if (page <= 0) page = 1;
        if (pageSize <= 0) pageSize = 10;

        // Execute queries sequentially to avoid DbContext concurrency issues
        var items = await _repo.GetPagedAsync(page, pageSize, search, cancellationToken);
        var count = await _repo.CountAsync(search, cancellationToken);

            Console.WriteLine($"MemberService.SearchAsync result - items count: {items.Count}, totalCount: {count}");

            return (items, count);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"MemberService.SearchAsync ERROR: {ex.Message}");
            Console.WriteLine($"MemberService.SearchAsync STACK TRACE: {ex.StackTrace}");
            throw;
        }
    }

    public async Task<Member> CreateAsync(Member member, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(member.MembershipNumber)) throw new ArgumentException("MembershipNumber is required");
        if (string.IsNullOrWhiteSpace(member.Email)) throw new ArgumentException("Email is required");
        member.CreatedAt = DateTime.UtcNow;
        member.UpdatedAt = DateTime.UtcNow;
        await _repo.CreateAsync(member, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return member;
    }

    public async Task<Member> UpdateAsync(int id, Member updated, CancellationToken cancellationToken = default)
    {
        var existing = await _repo.GetByIdAsync(id, cancellationToken);
        if (existing is null) throw new KeyNotFoundException($"Member {id} not found");
        existing.MembershipNumber = updated.MembershipNumber;
        existing.FirstName = updated.FirstName;
        existing.LastName = updated.LastName;
        existing.Email = updated.Email;
        existing.PhoneNumber = updated.PhoneNumber;
        existing.Address = updated.Address;
        existing.DateOfBirth = updated.DateOfBirth;
        existing.MembershipType = updated.MembershipType;
        existing.MembershipStartDate = updated.MembershipStartDate;
        existing.MembershipEndDate = updated.MembershipEndDate;
        existing.Status = updated.Status;
        existing.MaxBooksAllowed = updated.MaxBooksAllowed;
        existing.CurrentBooksCount = updated.CurrentBooksCount;
        existing.TotalFinesOwed = updated.TotalFinesOwed;
        existing.MaxFineLimit = updated.MaxFineLimit;
        existing.UpdatedAt = DateTime.UtcNow;
        await _repo.UpdateAsync(existing, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return existing;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        await _repo.DeleteAsync(id, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    // Member-specific methods
    public async Task<MemberDashboardDto> GetMemberDashboardAsync(int memberId, CancellationToken cancellationToken = default)
    {
        var member = await _repo.GetByIdAsync(memberId, cancellationToken);
        if (member == null) throw new KeyNotFoundException($"Member {memberId} not found");

        // Get profile info
        var profile = await GetMemberProfileAsync(memberId, cancellationToken);

        // Get stats
        var stats = await GetMemberStatsAsync(memberId, cancellationToken);

        // Get current borrowings
        var currentBorrowings = await GetCurrentBorrowingsAsync(memberId, cancellationToken);

        // Get active reservations
        var activeReservations = await GetActiveReservationsAsync(memberId, cancellationToken);

        // Get pending fines
        var pendingFines = await GetPendingFinesAsync(memberId, cancellationToken);

        // Get recent notifications
        var recentNotifications = await GetRecentNotificationsAsync(memberId, cancellationToken);

        // Get quick actions
        var quickActions = GetQuickActions(member);

        return new MemberDashboardDto(
            profile,
            stats,
            currentBorrowings,
            activeReservations,
            pendingFines,
            recentNotifications,
            quickActions
        );
    }

    public async Task<MemberProfileDto> GetMemberProfileAsync(int memberId, CancellationToken cancellationToken = default)
    {
        var member = await _repo.GetByIdAsync(memberId, cancellationToken);
        if (member == null) throw new KeyNotFoundException($"Member {memberId} not found");

        return new MemberProfileDto(
            member.Id,
            member.MembershipNumber,
            member.FirstName,
            member.LastName,
            member.Email,
            member.PhoneNumber,
            member.MembershipType.ToString(),
            member.MembershipStartDate,
            member.MembershipEndDate,
            member.Status.ToString(),
            member.MaxBooksAllowed,
            member.CurrentBooksCount,
            member.TotalFinesOwed,
            member.MaxFineLimit
        );
    }

    public async Task UpdateMemberProfileAsync(int memberId, UpdateMemberProfileRequest request, CancellationToken cancellationToken = default)
    {
        var member = await _repo.GetByIdAsync(memberId, cancellationToken);
        if (member == null) throw new KeyNotFoundException($"Member {memberId} not found");

        member.FirstName = request.FirstName;
        member.LastName = request.LastName;
        member.PhoneNumber = request.PhoneNumber;
        member.Address = request.Address;
        member.UpdatedAt = DateTime.UtcNow;

        await _repo.UpdateAsync(member, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    public async Task<MemberTransactionHistoryDto> GetMemberTransactionHistoryAsync(int memberId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        // Get current borrowings
        var currentBorrowings = await GetCurrentBorrowingsDetailedAsync(memberId, cancellationToken);

        // Get returned books with pagination
        var returnedBooks = await GetReturnedBooksAsync(memberId, page, pageSize, cancellationToken);
        var totalReturnedBooks = await GetTotalReturnedBooksCountAsync(memberId, cancellationToken);

        var paginationInfo = new PaginationInfo(
            page,
            (int)Math.Ceiling((double)totalReturnedBooks / pageSize),
            totalReturnedBooks,
            pageSize,
            page * pageSize < totalReturnedBooks,
            page > 1
        );

        return new MemberTransactionHistoryDto(currentBorrowings, returnedBooks, paginationInfo);
    }

    public async Task<MemberReservationHistoryDto> GetMemberReservationHistoryAsync(int memberId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var activeReservations = await GetActiveReservationsDetailedAsync(memberId, cancellationToken);
        var completedReservations = await GetCompletedReservationsAsync(memberId, page, pageSize, cancellationToken);
        var cancelledReservations = await GetCancelledReservationsAsync(memberId, page, pageSize, cancellationToken);

        var totalCompleted = await GetTotalCompletedReservationsCountAsync(memberId, cancellationToken);
        var paginationInfo = new PaginationInfo(
            page,
            (int)Math.Ceiling((double)totalCompleted / pageSize),
            totalCompleted,
            pageSize,
            page * pageSize < totalCompleted,
            page > 1
        );

        return new MemberReservationHistoryDto(activeReservations, completedReservations, cancelledReservations, paginationInfo);
    }

    public async Task<MemberFineHistoryDto> GetMemberFineHistoryAsync(int memberId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var pendingFines = await GetPendingFinesDetailedAsync(memberId, cancellationToken);
        var paidFines = await GetPaidFinesAsync(memberId, page, pageSize, cancellationToken);
        var waivedFines = await GetWaivedFinesAsync(memberId, page, pageSize, cancellationToken);

        var totalFines = await GetTotalFinesCountAsync(memberId, cancellationToken);
        var totalPendingAmount = pendingFines.Sum(f => f.Amount);
        var totalPaidAmount = paidFines.Sum(f => f.Amount) + waivedFines.Sum(f => f.Amount);

        var paginationInfo = new PaginationInfo(
            page,
            (int)Math.Ceiling((double)totalFines / pageSize),
            totalFines,
            pageSize,
            page * pageSize < totalFines,
            page > 1
        );

        return new MemberFineHistoryDto(pendingFines, paidFines, waivedFines, totalPendingAmount, totalPaidAmount, paginationInfo);
    }

    public async Task<MemberReviewHistoryDto> GetMemberReviewHistoryAsync(int memberId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var reviews = await GetMemberReviewsAsync(memberId, page, pageSize, cancellationToken);
        var totalReviews = await GetTotalReviewsCountAsync(memberId, cancellationToken);

        var paginationInfo = new PaginationInfo(
            page,
            (int)Math.Ceiling((double)totalReviews / pageSize),
            totalReviews,
            pageSize,
            page * pageSize < totalReviews,
            page > 1
        );

        return new MemberReviewHistoryDto(reviews, paginationInfo);
    }

    public async Task<MemberSettingsDto> GetMemberSettingsAsync(int memberId, CancellationToken cancellationToken = default)
    {
        // For now, return default settings. In a real implementation, you'd store this in the database
        return new MemberSettingsDto(
            EmailNotifications: true,
            SmsNotifications: false,
            ReservationReminders: true,
            DueDateReminders: true,
            NewBookNotifications: false,
            FineNotifications: true,
            PreferredLanguage: "en",
            Theme: "light"
        );
    }

    public async Task UpdateMemberSettingsAsync(int memberId, UpdateMemberSettingsRequest request, CancellationToken cancellationToken = default)
    {
        // For now, just validate the member exists. In a real implementation, you'd save this to the database
        var member = await _repo.GetByIdAsync(memberId, cancellationToken);
        if (member == null) throw new KeyNotFoundException($"Member {memberId} not found");

        // In a real implementation, you'd save the settings here
    }

    public async Task<bool> CanMemberBorrowBookAsync(int memberId, int bookId, CancellationToken cancellationToken = default)
    {
        var member = await _repo.GetByIdAsync(memberId, cancellationToken);
        if (member == null) return false;

        var book = await _bookRepo.GetByIdAsync(bookId, cancellationToken);
        if (book == null || book.Status != BookStatus.Available) return false;

        // Check membership limits
        if (member.CurrentBooksCount >= member.MaxBooksAllowed) return false;
        if (member.Status != MemberStatus.Active) return false;
        if (member.TotalFinesOwed >= member.MaxFineLimit) return false;

        return true;
    }

    public async Task<bool> CanMemberReserveBookAsync(int memberId, int bookId, CancellationToken cancellationToken = default)
    {
        var member = await _repo.GetByIdAsync(memberId, cancellationToken);
        if (member == null) return false;

        var book = await _bookRepo.GetByIdAsync(bookId, cancellationToken);
        if (book == null || book.Status != BookStatus.Available) return false;

        // Check if member already has this book reserved
        var existingReservation = await _reservationRepo.GetActiveByMemberAndBookAsync(memberId, bookId, cancellationToken);
        if (existingReservation != null) return false;

        if (member.Status != MemberStatus.Active) return false;

        return true;
    }

    // Helper methods
    private async Task<MemberStatsDto> GetMemberStatsAsync(int memberId, CancellationToken cancellationToken)
    {
        // This would typically query the database for aggregated statistics
        // For now, returning mock data structure
        var member = await _repo.GetByIdAsync(memberId, cancellationToken);
        if (member == null) throw new KeyNotFoundException($"Member {memberId} not found");

        return new MemberStatsDto(
            TotalBorrowedBooks: 45,
            CurrentlyBorrowedBooks: member.CurrentBooksCount,
            OverdueBooks: 2,
            TotalReservations: 8,
            ActiveReservations: 3,
            TotalFinesPaid: 25.50m,
            CurrentFines: member.TotalFinesOwed,
            BooksReturnedOnTime: 35,
            BooksReturnedLate: 8,
            AverageRatingGiven: 4.2,
            TotalReviewsWritten: 12,
            LastActivityDate: DateTime.UtcNow.AddDays(-1)
        );
    }

    private async Task<List<MemberTransactionSummaryDto>> GetCurrentBorrowingsAsync(int memberId, CancellationToken cancellationToken)
    {
        var (items, _) = await _transactionRepo.GetActiveByMemberAsync(memberId, cancellationToken);
        return items.Select(t => new MemberTransactionSummaryDto(
            t.Id,
            t.Book.Title,
            t.Book.Author,
            t.TransactionNumber,
            t.BorrowDate,
            t.DueDate,
            t.IsOverdue(),
            t.GetDaysOverdue(),
            t.FineAmount ?? 0
        )).ToList();
    }

    private async Task<List<MemberReservationSummaryDto>> GetActiveReservationsAsync(int memberId, CancellationToken cancellationToken)
    {
        var (items, _) = await _reservationRepo.GetActiveByMemberAsync(memberId, 1, 100, cancellationToken);
        return items.Select(r => new MemberReservationSummaryDto(
            r.Id,
            r.Book.Title,
            r.Book.Author,
            r.ReservationDate,
            r.ExpiryDate,
            r.QueuePosition,
            r.Status.ToString()
        )).ToList();
    }

    private async Task<List<MemberFineSummaryDto>> GetPendingFinesAsync(int memberId, CancellationToken cancellationToken)
    {
        var (items, _) = await _fineRepo.GetPendingByMemberAsync(memberId, cancellationToken);
        return items.Select(f => new MemberFineSummaryDto(
            f.Id,
            f.Book.Title,
            f.Amount,
            f.IssueDate,
            f.Reason,
            f.Status.ToString(),
            null
        )).ToList();
    }

    private async Task<List<MemberNotificationDto>> GetRecentNotificationsAsync(int memberId, CancellationToken cancellationToken)
    {
        var (items, _) = await _notificationRepo.GetRecentByMemberAsync(memberId, 5, cancellationToken);
        return items.Select(n => new MemberNotificationDto(
            n.Id,
            n.Title,
            n.Message,
            n.Type.ToString(),
            n.CreatedAt,
            n.IsRead
        )).ToList();
    }

    private List<MemberQuickActionDto> GetQuickActions(Member member)
    {
        var actions = new List<MemberQuickActionDto>
        {
            new("Borrow Book", "Search and borrow a new book", "borrow", "book-open", true, null),
            new("Reserve Book", "Reserve a book that's currently unavailable", "reserve", "calendar", member.Status == MemberStatus.Active, null),
            new("Return Book", "Return books you've borrowed", "return", "arrow-left", member.CurrentBooksCount > 0, null),
            new("View Profile", "Update your profile information", "profile", "user", true, null)
        };

        if (member.TotalFinesOwed > 0)
        {
            actions.Add(new MemberQuickActionDto("Pay Fines", $"Pay your outstanding fines (${member.TotalFinesOwed})", "pay-fines", "currency-dollar", true, $"{member.TotalFinesOwed:C}"));
        }

        return actions;
    }

    // Additional helper methods for detailed data retrieval
    private async Task<List<MemberTransactionDetailDto>> GetCurrentBorrowingsDetailedAsync(int memberId, CancellationToken cancellationToken)
    {
        var (items, _) = await _transactionRepo.GetActiveByMemberAsync(memberId, cancellationToken);
        return items.Select(t => new MemberTransactionDetailDto(
            t.Id,
            t.TransactionNumber,
            t.Book.Title,
            t.Book.Author,
            t.Book.ISBN,
            t.BorrowDate,
            null,
            t.DueDate,
            t.IsOverdue(),
            t.GetDaysOverdue(),
            t.FineAmount ?? 0,
            t.Status.ToString(),
            t.Notes
        )).ToList();
    }

    private async Task<List<MemberTransactionDetailDto>> GetReturnedBooksAsync(int memberId, int page, int pageSize, CancellationToken cancellationToken)
    {
        var (items, _) = await _transactionRepo.GetReturnedByMemberAsync(memberId, page, pageSize, cancellationToken);
        return items.Select(t => new MemberTransactionDetailDto(
            t.Id,
            t.TransactionNumber,
            t.Book.Title,
            t.Book.Author,
            t.Book.ISBN,
            t.BorrowDate,
            t.ReturnDate,
            t.DueDate,
            t.IsOverdue(),
            t.GetDaysOverdue(),
            t.FineAmount ?? 0,
            t.Status.ToString(),
            t.Notes
        )).ToList();
    }

    private async Task<List<MemberReservationDetailDto>> GetActiveReservationsDetailedAsync(int memberId, CancellationToken cancellationToken)
    {
        var (items, _) = await _reservationRepo.GetActiveByMemberAsync(memberId, 1, 100, cancellationToken);
        return items.Select(r => new MemberReservationDetailDto(
            r.Id,
            r.ReservationNumber,
            r.Book.Title,
            r.Book.Author,
            r.ReservationDate,
            r.ExpiryDate,
            null,
            r.QueuePosition,
            r.Status.ToString(),
            r.Notes
        )).ToList();
    }

    private async Task<List<MemberReservationDetailDto>> GetCompletedReservationsAsync(int memberId, int page, int pageSize, CancellationToken cancellationToken)
    {
        var (items, _) = await _reservationRepo.GetCompletedByMemberAsync(memberId, page, pageSize, cancellationToken);
        return items.Select(r => new MemberReservationDetailDto(
            r.Id,
            r.ReservationNumber,
            r.Book.Title,
            r.Book.Author,
            r.ReservationDate,
            r.ExpiryDate,
            r.FulfilledDate,
            r.QueuePosition,
            r.Status.ToString(),
            r.Notes
        )).ToList();
    }

    private async Task<List<MemberReservationDetailDto>> GetCancelledReservationsAsync(int memberId, int page, int pageSize, CancellationToken cancellationToken)
    {
        var (items, _) = await _reservationRepo.GetCancelledByMemberAsync(memberId, page, pageSize, cancellationToken);
        return items.Select(r => new MemberReservationDetailDto(
            r.Id,
            r.ReservationNumber,
            r.Book.Title,
            r.Book.Author,
            r.ReservationDate,
            r.ExpiryDate,
            null,
            r.QueuePosition,
            r.Status.ToString(),
            r.Notes
        )).ToList();
    }

    private async Task<List<MemberFineDetailDto>> GetPendingFinesDetailedAsync(int memberId, CancellationToken cancellationToken)
    {
        var (items, _) = await _fineRepo.GetPendingByMemberAsync(memberId, cancellationToken);
        return items.Select(f => new MemberFineDetailDto(
            f.Id,
            f.FineNumber,
            f.Book.Title,
            f.Reason,
            f.Amount,
            f.IssueDate,
            null,
            f.Status.ToString(),
            null,
            f.Notes
        )).ToList();
    }

    private async Task<List<MemberFineDetailDto>> GetPaidFinesAsync(int memberId, int page, int pageSize, CancellationToken cancellationToken)
    {
        var (items, _) = await _fineRepo.GetPaidByMemberAsync(memberId, page, pageSize, cancellationToken);
        return items.Select(f => new MemberFineDetailDto(
            f.Id,
            f.FineNumber,
            f.Book.Title,
            f.Reason,
            f.Amount,
            f.IssueDate,
            f.PaymentDate,
            f.Status.ToString(),
            f.PaymentMethod,
            f.Notes
        )).ToList();
    }

    private async Task<List<MemberFineDetailDto>> GetWaivedFinesAsync(int memberId, int page, int pageSize, CancellationToken cancellationToken)
    {
        var (items, _) = await _fineRepo.GetWaivedByMemberAsync(memberId, page, pageSize, cancellationToken);
        return items.Select(f => new MemberFineDetailDto(
            f.Id,
            f.FineNumber,
            f.Book.Title,
            f.Reason,
            f.Amount,
            f.IssueDate,
            null,
            f.Status.ToString(),
            null,
            f.Notes
        )).ToList();
    }

    private async Task<List<MemberReviewDetailDto>> GetMemberReviewsAsync(int memberId, int page, int pageSize, CancellationToken cancellationToken)
    {
        var (items, _) = await _reviewRepo.GetByMemberAsync(memberId, page, pageSize, cancellationToken);
        return items.Select(r => new MemberReviewDetailDto(
            r.Id,
            r.Book.Title,
            r.Book.Author,
            r.Rating,
            r.Comment,
            r.CreatedAt,
            r.IsApproved,
            r.HelpfulVotes
        )).ToList();
    }

    // Count methods
    private async Task<int> GetTotalReturnedBooksCountAsync(int memberId, CancellationToken cancellationToken)
        => await _transactionRepo.GetReturnedCountByMemberAsync(memberId, cancellationToken);

    private async Task<int> GetTotalCompletedReservationsCountAsync(int memberId, CancellationToken cancellationToken)
        => await _reservationRepo.GetCompletedCountByMemberAsync(memberId, cancellationToken);

    private async Task<int> GetTotalFinesCountAsync(int memberId, CancellationToken cancellationToken)
        => await _fineRepo.GetTotalCountByMemberAsync(memberId, cancellationToken);

    private async Task<int> GetTotalReviewsCountAsync(int memberId, CancellationToken cancellationToken)
        => await _reviewRepo.GetCountByMemberAsync(memberId, cancellationToken);
}


