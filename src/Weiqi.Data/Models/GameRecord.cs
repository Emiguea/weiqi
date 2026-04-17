namespace Weiqi.Data.Models;

public class GameRecord
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? BlackPlayer { get; set; }
    public string? WhitePlayer { get; set; }
    public int BoardSize { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? Notes { get; set; }

    public List<MoveRecord> Moves { get; set; } = new();
}
