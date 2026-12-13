using System.ComponentModel.DataAnnotations;

public class Book
{
    public int Id { get; set; }

    [Required] public string Title { get; set; } = string.Empty;

    [Required, MinLength(1)] public List<string> Authors { get; set; } = new();

    [Required, MinLength(1)] public List<string> Genres { get; set; } = new();

    [Required] public string ISBN { get; set; } = string.Empty;

    public string? PosterUrl { get; set; }

    public decimal Price { get; set; }

    public int NbPages { get; set; }

    public int? PublicationYear { get; set; }

    public string? Language { get; set; }

    public string? Publisher { get; set; }

    [Required] public string Description { get; set; } = string.Empty;

    [Required] public int AuthorUserId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
