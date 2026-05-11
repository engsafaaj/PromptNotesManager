namespace PromptNotesManager.Core.Models;

public sealed class PromptTemplate
{
    public int Id { get; set; }
    public string TitleAr { get; set; } = string.Empty;
    public string TitleEn { get; set; } = string.Empty;
    public string BodyAr { get; set; } = string.Empty;
    public string BodyEn { get; set; } = string.Empty;
    public string? CategoryKey { get; set; }
    public int SortOrder { get; set; }
}
