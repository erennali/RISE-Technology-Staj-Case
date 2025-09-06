using Library.Domain.Enums;

namespace Library.API.DTOs;

public class CreateBookRequest
{
    public string ISBN { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string? Publisher { get; set; }
    public DateTime? PublicationDate { get; set; }
    public string? Description { get; set; }
    public int CategoryId { get; set; }
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }
    public string? Language { get; set; }
    public int PageCount { get; set; }
    public string? ImageUrl { get; set; }
    public decimal? Price { get; set; }
    public int Status { get; set; } = 0; // Available = 0
}
