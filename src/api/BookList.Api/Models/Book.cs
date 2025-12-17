using System.Text.Json.Serialization;

namespace BookList.Api.Models;

public enum BookStatus { ToRead = 0, Reading = 1, Finished = 2 }

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public BookStatus Status { get; set; } = BookStatus.ToRead;
    public int? Rating { get; set; } // 1-5
    public string? Notes { get; set; }
    public DateOnly? StartedOn { get; set; }
    public DateOnly? FinishedOn { get; set; }
}