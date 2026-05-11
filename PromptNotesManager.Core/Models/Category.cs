namespace PromptNotesManager.Core.Models;

public sealed class Category
{
    public int Id { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string? IconKey { get; set; }
    public int SortOrder { get; set; }
}
