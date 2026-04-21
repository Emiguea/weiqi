using System.Collections.ObjectModel;

namespace Weiqi.Core;

public class Move
{
    private readonly ReadOnlyCollection<Position> _capturedStones;

    public int MoveNumber { get; }
    public StoneColor Color { get; }
    public Position? Position { get; }
    public bool IsPass { get; }
    public IReadOnlyList<Position> CapturedStones => _capturedStones;

    private Move(int moveNumber, StoneColor color, Position? position, bool isPass, List<Position> capturedStones)
    {
        MoveNumber = moveNumber;
        Color = color;
        Position = position;
        IsPass = isPass;
        _capturedStones = new ReadOnlyCollection<Position>(new List<Position>(capturedStones));
    }

    public static Move CreatePass(StoneColor color, int moveNumber)
    {
        return new Move(
            moveNumber: moveNumber,
            color: color,
            position: null,
            isPass: true,
            capturedStones: new List<Position>());
    }

    public static Move CreateStone(StoneColor color, Position position, int moveNumber, IEnumerable<Position>? captured = null)
    {
        var capturedList = captured == null ? new List<Position>() : new List<Position>(captured);

        return new Move(
            moveNumber: moveNumber,
            color: color,
            position: position,
            isPass: false,
            capturedStones: capturedList);
    }
}
