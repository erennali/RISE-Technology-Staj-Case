namespace Library.Application.DTOs;

public record ExtendMembershipRequest(
    DateTime NewEndDate,
    string? Reason = null
);

// Member Dashboard DTOs
public record MemberDashboardDto(
    MemberProfileDto Profile,
    MemberStatsDto Stats,
    List<MemberTransactionSummaryDto> CurrentBorrowings,
    List<MemberReservationSummaryDto> ActiveReservations,
    List<MemberFineSummaryDto> PendingFines,
    List<MemberNotificationDto> RecentNotifications,
    List<MemberQuickActionDto> QuickActions
);

public record MemberProfileDto(
    int Id,
    string MembershipNumber,
    string FirstName,
    string LastName,
    string Email,
    string? PhoneNumber,
    string MembershipType,
    DateTime MembershipStartDate,
    DateTime MembershipEndDate,
    string Status,
    int MaxBooksAllowed,
    int CurrentBooksCount,
    decimal TotalFinesOwed,
    decimal MaxFineLimit
);

public record MemberStatsDto(
    int TotalBorrowedBooks,
    int CurrentlyBorrowedBooks,
    int OverdueBooks,
    int TotalReservations,
    int ActiveReservations,
    decimal TotalFinesPaid,
    decimal CurrentFines,
    int BooksReturnedOnTime,
    int BooksReturnedLate,
    double AverageRatingGiven,
    int TotalReviewsWritten,
    DateTime? LastActivityDate
);

public record MemberTransactionSummaryDto(
    int TransactionId,
    string BookTitle,
    string BookAuthor,
    string TransactionNumber,
    DateTime BorrowDate,
    DateTime DueDate,
    bool IsOverdue,
    int DaysOverdue,
    decimal FineAmount
);

public record MemberReservationSummaryDto(
    int ReservationId,
    string BookTitle,
    string BookAuthor,
    DateTime ReservationDate,
    DateTime ExpiryDate,
    int QueuePosition,
    string Status
);

public record MemberFineSummaryDto(
    int FineId,
    string BookTitle,
    decimal Amount,
    DateTime IssueDate,
    string Reason,
    string Status,
    DateTime? PaymentDate
);

public record MemberNotificationDto(
    int Id,
    string Title,
    string Message,
    string Type,
    DateTime CreatedAt,
    bool IsRead
);

public record MemberQuickActionDto(
    string Name,
    string Description,
    string Action,
    string Icon,
    bool IsEnabled,
    string? Badge
);

// Member Profile Update DTOs
public record UpdateMemberProfileRequest(
    string FirstName,
    string LastName,
    string? PhoneNumber,
    string? Address
);

// Member Transaction History DTO
public record MemberTransactionHistoryDto(
    List<MemberTransactionDetailDto> CurrentBorrowings,
    List<MemberTransactionDetailDto> ReturnedBooks,
    PaginationInfo Pagination
);

public record MemberTransactionDetailDto(
    int TransactionId,
    string TransactionNumber,
    string BookTitle,
    string BookAuthor,
    string BookIsbn,
    DateTime BorrowDate,
    DateTime? ReturnDate,
    DateTime DueDate,
    bool IsOverdue,
    int DaysOverdue,
    decimal FineAmount,
    string Status,
    string? Notes
);

// Member Reservation History DTO
public record MemberReservationHistoryDto(
    List<MemberReservationDetailDto> ActiveReservations,
    List<MemberReservationDetailDto> CompletedReservations,
    List<MemberReservationDetailDto> CancelledReservations,
    PaginationInfo Pagination
);

public record MemberReservationDetailDto(
    int ReservationId,
    string ReservationNumber,
    string BookTitle,
    string BookAuthor,
    DateTime ReservationDate,
    DateTime ExpiryDate,
    DateTime? FulfilledDate,
    int QueuePosition,
    string Status,
    string? Notes
);

// Member Fine History DTO
public record MemberFineHistoryDto(
    List<MemberFineDetailDto> PendingFines,
    List<MemberFineDetailDto> PaidFines,
    List<MemberFineDetailDto> WaivedFines,
    decimal TotalPendingAmount,
    decimal TotalPaidAmount,
    PaginationInfo Pagination
);

public record MemberFineDetailDto(
    int FineId,
    string FineNumber,
    string BookTitle,
    string Reason,
    decimal Amount,
    DateTime IssueDate,
    DateTime? PaymentDate,
    string Status,
    string? PaymentMethod,
    string? Notes
);

// Member Review History DTO
public record MemberReviewHistoryDto(
    List<MemberReviewDetailDto> Reviews,
    PaginationInfo Pagination
);

public record MemberReviewDetailDto(
    int ReviewId,
    string BookTitle,
    string BookAuthor,
    int Rating,
    string? Comment,
    DateTime CreatedAt,
    bool IsApproved,
    int? HelpfulVotes
);

// Member Settings DTOs
public record MemberSettingsDto(
    bool EmailNotifications,
    bool SmsNotifications,
    bool ReservationReminders,
    bool DueDateReminders,
    bool NewBookNotifications,
    bool FineNotifications,
    string PreferredLanguage,
    string Theme
);

public record UpdateMemberSettingsRequest(
    bool EmailNotifications,
    bool SmsNotifications,
    bool ReservationReminders,
    bool DueDateReminders,
    bool NewBookNotifications,
    bool FineNotifications,
    string PreferredLanguage,
    string Theme
);

// Pagination Info
public record PaginationInfo(
    int CurrentPage,
    int TotalPages,
    int TotalItems,
    int PageSize,
    bool HasNextPage,
    bool HasPreviousPage
);
