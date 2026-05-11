namespace PromptNotesManager.Core.Models;

public sealed class Prompt
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public int? CategoryId { get; set; }
    public string ColorKey { get; set; } = "yellow";
    public bool IsFavorite { get; set; }
    public bool IsPinned { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? LastUsedAt { get; set; }
    public int UseCount { get; set; }
    public bool IsDeleted { get; set; }

    public List<Tag> Tags { get; set; } = new();
    public Category? Category { get; set; }
}
