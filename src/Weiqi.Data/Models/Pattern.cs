namespace Weiqi.Data.Models;

public class Pattern
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Category { get; set; } = string.Empty;
    public int BoardSize { get; set; }
    public DateTime CreatedAt { get; set; }

    public List<PatternMove> Moves { get; set; } = new();
}

public class PatternMove
{
    public int Id { get; set; }
    public int PatternId { get; set; }
    public int MoveNumber { get; set; }
    public int Color { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    public string? Comment { get; set; }
}
