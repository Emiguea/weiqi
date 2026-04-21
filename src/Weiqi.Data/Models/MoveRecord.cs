namespace Weiqi.Data.Models;

public class MoveRecord
{
    public int Id { get; set; }
    public int GameRecordId { get; set; }
    public int MoveNumber { get; set; }
    public int Color { get; set; }
    public int? X { get; set; }
    public int? Y { get; set; }
    public bool IsPass { get; set; }
    public string? CapturedStones { get; set; }
}
