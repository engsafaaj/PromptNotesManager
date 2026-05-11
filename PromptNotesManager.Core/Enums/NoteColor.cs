namespace PromptNotesManager.Core.Enums;

public enum NoteColor
{
    Yellow,
    Green,
    Purple,
    Blue,
    Pink,
    Orange
}

public static class NoteColorExtensions
{
    public static string ToKey(this NoteColor color) => color switch
    {
        NoteColor.Yellow => "yellow",
        NoteColor.Green  => "green",
        NoteColor.Purple => "purple",
        NoteColor.Blue   => "blue",
        NoteColor.Pink   => "pink",
        NoteColor.Orange => "orange",
        _ => "yellow"
    };

    public static NoteColor FromKey(string? key) => key?.ToLowerInvariant() switch
    {
        "green"  => NoteColor.Green,
        "purple" => NoteColor.Purple,
        "blue"   => NoteColor.Blue,
        "pink"   => NoteColor.Pink,
        "orange" => NoteColor.Orange,
        _        => NoteColor.Yellow
    };
}
