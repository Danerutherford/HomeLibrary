using Server.Enums;
using System.ComponentModel.DataAnnotations;

namespace Server.Models;

public class Book
{
    public Guid BookId {get; private set;}

    [Required]
    [MaxLength(255)]
    public required string Title {get; set;}
    [MaxLength(2000)]
    public string? Summary {get; set;}
    [MaxLength(5000)]
    public string? Review {get; set;}
    [Range(1, 5)]
    public int? Rating {get; set;}
    public Genre? Genre {get; set;}
    public byte[]? Cover {get; set;}
    public string Author {get; set;} = "Unknown";
    public DateTime CreatedAt {get; private set;} = DateTime.UtcNow;
    public int? PublishedYear {get; set;}
    public bool IsRead {get; set;} = false;
}

public record BookDto(string Title, string? Summary, string? Review, int? Rating, Genre? Genre, byte[]? Cover, bool IsRead);