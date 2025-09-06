using Library.Application.Abstractions.Repositories;
using Library.Application.Abstractions.Services;
using Library.Application.DTOs;
using Library.Domain.Entities;

namespace Library.Application.Services;

public class ReviewService : IReviewService
{
    private readonly IReviewRepository _reviews;
    private readonly IBookRepository _books;
    private readonly IMemberRepository _members;

    public ReviewService(IReviewRepository reviews, IBookRepository books, IMemberRepository members)
    {
        _reviews = reviews;
        _books = books;
        _members = members;
    }

    public async Task<ReviewResponseDto> CreateAsync(CreateReviewRequest request, CancellationToken ct = default)
    {
        var book = await _books.GetByIdAsync(request.BookId, ct) ?? throw new InvalidOperationException("Book not found");
        var member = await _members.GetByIdAsync(request.MemberId, ct) ?? throw new InvalidOperationException("Member not found");
        var entity = new Review
        {
            BookId = request.BookId,
            MemberId = request.MemberId,
            Rating = request.Rating,
            Comment = request.Comment,
            ReviewDate = DateTime.UtcNow,
            IsApproved = false
        };
        var created = await _reviews.CreateAsync(entity, ct);
        return Map(created);
    }

    public async Task<ReviewResponseDto> UpdateAsync(int id, UpdateReviewRequest request, CancellationToken ct = default)
    {
        var entity = await _reviews.GetByIdAsync(id, ct) ?? throw new InvalidOperationException("Review not found");
        entity.Rating = request.Rating;
        entity.Comment = request.Comment;
        entity.ReviewDate = DateTime.UtcNow;
        var updated = await _reviews.UpdateAsync(entity, ct);
        return Map(updated);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        await _reviews.DeleteAsync(id, ct);
    }

    public async Task<ReviewResponseDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var entity = await _reviews.GetByIdAsync(id, ct);
        return entity == null ? null : Map(entity);
    }

    public async Task<PagedResult<ReviewResponseDto>> GetByBookAsync(int bookId, int page, int pageSize, CancellationToken ct = default)
    {
        var (items, total) = await _reviews.GetByBookAsync(bookId, page, pageSize, ct);
        return new PagedResult<ReviewResponseDto>(items.Select(Map).ToList(), total, page, pageSize);
    }

    public async Task<PagedResult<ReviewResponseDto>> GetByMemberAsync(int memberId, int page, int pageSize, CancellationToken ct = default)
    {
        var (items, total) = await _reviews.GetByMemberAsync(memberId, page, pageSize, ct);
        return new PagedResult<ReviewResponseDto>(items.Select(Map).ToList(), total, page, pageSize);
    }

    public async Task<PagedResult<ReviewResponseDto>> GetApprovedAsync(int page, int pageSize, CancellationToken ct = default)
    {
        var (items, total) = await _reviews.GetApprovedAsync(page, pageSize, ct);
        return new PagedResult<ReviewResponseDto>(items.Select(Map).ToList(), total, page, pageSize);
    }

    public async Task<PagedResult<ReviewResponseDto>> GetPendingAsync(int page, int pageSize, CancellationToken ct = default)
    {
        var (items, total) = await _reviews.GetPendingAsync(page, pageSize, ct);
        return new PagedResult<ReviewResponseDto>(items.Select(Map).ToList(), total, page, pageSize);
    }

    public async Task ApproveAsync(int id, CancellationToken ct = default)
    {
        var entity = await _reviews.GetByIdAsync(id, ct) ?? throw new InvalidOperationException("Review not found");
        entity.IsApproved = true;
        await _reviews.UpdateAsync(entity, ct);
    }

    public async Task RejectAsync(int id, RejectReviewRequest request, CancellationToken ct = default)
    {
        var entity = await _reviews.GetByIdAsync(id, ct) ?? throw new InvalidOperationException("Review not found");
        entity.IsApproved = false;
        entity.Comment = string.IsNullOrWhiteSpace(request.Reason) ? entity.Comment : $"[REJECTED] {request.Reason} | {entity.Comment}";
        await _reviews.UpdateAsync(entity, ct);
    }

    public async Task<BookReviewStatsDto> GetBookStatsAsync(int bookId, CancellationToken ct = default)
    {
        var book = await _books.GetByIdAsync(bookId, ct) ?? throw new InvalidOperationException("Book not found");
        var count = await _reviews.GetReviewCountAsync(bookId, ct);
        var avg = await _reviews.GetAverageRatingAsync(bookId, ct);
        // Buckets by rating
        var (items, _) = await _reviews.GetByBookAsync(bookId, 1, int.MaxValue, ct);
        var one = items.Count(r => r.Rating == 1);
        var two = items.Count(r => r.Rating == 2);
        var three = items.Count(r => r.Rating == 3);
        var four = items.Count(r => r.Rating == 4);
        var five = items.Count(r => r.Rating == 5);
        var approved = items.Count(r => r.IsApproved);
        var pending = items.Count - approved;
        return new BookReviewStatsDto(book.Id, book.Title, items.Count, approved, pending, avg, one, two, three, four, five);
    }

    private static ReviewResponseDto Map(Review r)
        => new ReviewResponseDto(r.Id, r.BookId, r.Book?.Title ?? string.Empty, r.MemberId, (r.Member?.FirstName + " " + r.Member?.LastName).Trim(), r.Rating, r.Comment, r.ReviewDate, r.IsApproved);
}


