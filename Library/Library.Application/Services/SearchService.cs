using Library.Application.Abstractions.Repositories;
using Library.Application.Abstractions.Services;
using Library.Application.DTOs;

namespace Library.Application.Services;

public class SearchService : ISearchService
{
    private readonly ISearchRepository _repo;

    public SearchService(ISearchRepository repo)
    {
        _repo = repo;
    }

    public async Task<GlobalSearchResultDto> GlobalSearchAsync(string query, int page, int pageSize, string? type, CancellationToken ct = default)
    {
        var (books, total) = await _repo.SearchBooksAsync(query, page, pageSize, null, null, ct);
        var items = books.Select(b => new SearchResultItemDto(b.Id, "Book", b.Title, b.Description ?? string.Empty, b.ImageUrl, new Dictionary<string, object> { { "author", b.Author } })).ToList();
        return new GlobalSearchResultDto(query, total, page, pageSize, items);
    }

    public async Task<BookSearchResultDto> SearchBooksAsync(string query, int page, int pageSize, int? categoryId, string? author, string? language, bool? available, CancellationToken ct = default)
    {
        var (books, total) = await _repo.SearchBooksAsync(query, page, pageSize, null, author, ct);
        var results = books.Select(b => new BookSearchItemDto(b.Id, b.ISBN, b.Title, b.Author, b.Publisher, b.CategoryId, b.Category?.Name ?? string.Empty, b.TotalCopies, b.AvailableCopies, b.Language, b.PageCount, b.Price, null, 0, 0)).ToList();
        return new BookSearchResultDto(query, total, page, pageSize, results);
    }

    public async Task<MemberSearchResultDto> SearchMembersAsync(string query, int page, int pageSize, string? membershipType, string? status, CancellationToken ct = default)
    {
        var (members, total) = await _repo.SearchMembersAsync(query, page, pageSize, membershipType, ct);
        var results = members.Select(m => new MemberSearchItemDto(m.Id, m.MembershipNumber, m.FirstName, m.LastName, m.Email, m.PhoneNumber, m.MembershipType.ToString(), m.Status.ToString(), m.MembershipStartDate, m.MembershipEndDate, 0, 0, 0)).ToList();
        return new MemberSearchResultDto(query, total, page, pageSize, results);
    }

    public async Task<AdvancedSearchResultDto> AdvancedSearchAsync(string? title, string? author, string? isbn, int? categoryId, string? publisher, int? minPages, int? maxPages, decimal? minPrice, decimal? maxPrice, string? language, string? status, DateTime? publishedFrom, DateTime? publishedTo, int page, int pageSize, CancellationToken ct = default)
    {
        var (books, total) = await _repo.SearchBooksAsync(title ?? string.Empty, page, pageSize, null, author, ct);
        var results = books.Select(b => new BookSearchItemDto(b.Id, b.ISBN, b.Title, b.Author, b.Publisher, b.CategoryId, b.Category?.Name ?? string.Empty, b.TotalCopies, b.AvailableCopies, b.Language, b.PageCount, b.Price, null, 0, 0)).ToList();
        return new AdvancedSearchResultDto(total, page, pageSize, results, new Dictionary<string, object>());
    }

    public async Task<List<string>> GetSearchSuggestionsAsync(string query, string? type, int maxResults, CancellationToken ct = default)
    {
        var suggestions = await _repo.GetSearchSuggestionsAsync(query, maxResults, ct);
        return suggestions.Select(s => s.Text).ToList();
    }

    public async Task<List<PopularSearchDto>> GetPopularSearchesAsync(int maxResults, DateTime? fromDate, DateTime? toDate, CancellationToken ct = default)
    {
        var list = await _repo.GetPopularSearchesAsync(maxResults, ct);
        return list.Select(p => new PopularSearchDto(p.Query, p.Count, p.LastSearched)).ToList();
    }

    public Task<List<RecentSearchDto>> GetRecentSearchesAsync(int maxResults, CancellationToken ct = default)
    {
        return Task.FromResult(new List<RecentSearchDto>());
    }

    public Task SaveSearchAsync(SaveSearchRequest request, CancellationToken ct = default)
    {
        return Task.CompletedTask;
    }

    public Task<List<SavedSearchDto>> GetSavedSearchesAsync(CancellationToken ct = default)
    {
        return Task.FromResult(new List<SavedSearchDto>());
    }

    public Task DeleteSavedSearchAsync(int id, CancellationToken ct = default)
    {
        return Task.CompletedTask;
    }
}


