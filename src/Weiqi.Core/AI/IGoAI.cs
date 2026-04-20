namespace Weiqi.Core.AI;

public interface IGoAI
{
    string Name { get; }
    Position? GetNextMove(Board board, StoneColor color);
}
