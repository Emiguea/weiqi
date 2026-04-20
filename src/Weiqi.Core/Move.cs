namespace Weiqi.Core;

public class Move
{
    public int MoveNumber { get; set; }
    public StoneColor Color { get; set; }
    public Position? Position { get; set; }
    public bool IsPass { get; set; }
    public List<Position> CapturedStones { get; set; } = new();

    public static Move CreatePass(StoneColor color, int moveNumber)
    {
        return new Move
        {
            MoveNumber = moveNumber,
            Color = color,
            IsPass = true,
            Position = null
        };
    }

    public static Move CreateStone(StoneColor color, Position position, int moveNumber, List<Position>? captured = null)
    {
        return new Move
        {
            MoveNumber = moveNumber,
            Color = color,
            Position = position,
            IsPass = false,
            CapturedStones = captured ?? new List<Position>()
        };
    }
}
