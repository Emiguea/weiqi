namespace Weiqi.Core.AI;

public class GreedyAI : IGoAI
{
    public string Name => "贪心 AI";

    private static readonly double[,] PositionValues = new double[,]
    {
        { 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0 },
        { 0.0, 2.0, 2.0, 2.0, 2.0, 2.0, 2.0, 2.0, 2.0, 2.0, 2.0, 2.0, 2.0, 2.0, 2.0, 2.0, 2.0, 2.0, 0.0 },
        { 0.0, 2.0, 3.0, 3.0, 3.0, 3.0, 3.0, 3.0, 3.0, 3.0, 3.0, 3.0, 3.0, 3.0, 3.0, 3.0, 3.0, 2.0, 0.0 },
        { 0.0, 2.0, 3.0, 4.0, 4.0, 4.0, 4.0, 4.0, 4.0, 4.0, 4.0, 4.0, 4.0, 4.0, 4.0, 4.0, 3.0, 2.0, 0.0 },
        { 0.0, 2.0, 3.0, 4.0, 5.0, 5.0, 5.0, 5.0, 5.0, 5.0, 5.0, 5.0, 5.0, 5.0, 5.0, 4.0, 3.0, 2.0, 0.0 },
        { 0.0, 2.0, 3.0, 4.0, 5.0, 6.0, 6.0, 6.0, 6.0, 6.0, 6.0, 6.0, 6.0, 6.0, 5.0, 4.0, 3.0, 2.0, 0.0 },
        { 0.0, 2.0, 3.0, 4.0, 5.0, 6.0, 7.0, 7.0, 7.0, 7.0, 7.0, 7.0, 7.0, 6.0, 5.0, 4.0, 3.0, 2.0, 0.0 },
        { 0.0, 2.0, 3.0, 4.0, 5.0, 6.0, 7.0, 8.0, 8.0, 8.0, 8.0, 8.0, 7.0, 6.0, 5.0, 4.0, 3.0, 2.0, 0.0 },
        { 0.0, 2.0, 3.0, 4.0, 5.0, 6.0, 7.0, 8.0, 9.0, 9.0, 9.0, 8.0, 7.0, 6.0, 5.0, 4.0, 3.0, 2.0, 0.0 },
        { 0.0, 2.0, 3.0, 4.0, 5.0, 6.0, 7.0, 8.0, 9.0, 10.0, 9.0, 8.0, 7.0, 6.0, 5.0, 4.0, 3.0, 2.0, 0.0 },
        { 0.0, 2.0, 3.0, 4.0, 5.0, 6.0, 7.0, 8.0, 9.0, 9.0, 9.0, 8.0, 7.0, 6.0, 5.0, 4.0, 3.0, 2.0, 0.0 },
        { 0.0, 2.0, 3.0, 4.0, 5.0, 6.0, 7.0, 8.0, 8.0, 8.0, 8.0, 8.0, 7.0, 6.0, 5.0, 4.0, 3.0, 2.0, 0.0 },
        { 0.0, 2.0, 3.0, 4.0, 5.0, 6.0, 7.0, 7.0, 7.0, 7.0, 7.0, 7.0, 7.0, 6.0, 5.0, 4.0, 3.0, 2.0, 0.0 },
        { 0.0, 2.0, 3.0, 4.0, 5.0, 6.0, 6.0, 6.0, 6.0, 6.0, 6.0, 6.0, 6.0, 6.0, 5.0, 4.0, 3.0, 2.0, 0.0 },
        { 0.0, 2.0, 3.0, 4.0, 5.0, 5.0, 5.0, 5.0, 5.0, 5.0, 5.0, 5.0, 5.0, 5.0, 5.0, 4.0, 3.0, 2.0, 0.0 },
        { 0.0, 2.0, 3.0, 4.0, 4.0, 4.0, 4.0, 4.0, 4.0, 4.0, 4.0, 4.0, 4.0, 4.0, 4.0, 4.0, 3.0, 2.0, 0.0 },
        { 0.0, 2.0, 3.0, 3.0, 3.0, 3.0, 3.0, 3.0, 3.0, 3.0, 3.0, 3.0, 3.0, 3.0, 3.0, 3.0, 3.0, 2.0, 0.0 },
        { 0.0, 2.0, 2.0, 2.0, 2.0, 2.0, 2.0, 2.0, 2.0, 2.0, 2.0, 2.0, 2.0, 2.0, 2.0, 2.0, 2.0, 2.0, 0.0 },
        { 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0 }
    };

    private readonly Random _random = new();

    public Position? GetNextMove(Board board, StoneColor color)
    {
        var bestMoves = new List<(Position pos, double score)>();
        double bestScore = double.MinValue;

        for (int y = 0; y < board.Size; y++)
        {
            for (int x = 0; x < board.Size; x++)
            {
                var pos = new Position(x, y);
                if (board.CanPlaceStone(pos, color, out _))
                {
                    var score = EvaluateMove(board, pos, color);
                    if (score > bestScore)
                    {
                        bestScore = score;
                        bestMoves.Clear();
                        bestMoves.Add((pos, score));
                    }
                    else if (Math.Abs(score - bestScore) < 0.01)
                    {
                        bestMoves.Add((pos, score));
                    }
                }
            }
        }

        if (bestMoves.Count == 0)
            return null;

        return bestMoves[_random.Next(bestMoves.Count)].pos;
    }

    private double EvaluateMove(Board board, Position pos, StoneColor color)
    {
        double score = 0;
        var opponent = color.Opponent();

        score += GetPositionValue(pos, board.Size);

        var tempBoard = board.Clone();
        var capturedStones = tempBoard.PlaceStone(pos, color);

        score += capturedStones.Count * 15.0;

        var ownGroup = tempBoard.GetGroup(pos);
        var ownLiberties = tempBoard.CountLiberties(ownGroup);
        score += ownLiberties * 3.0;

        foreach (var neighbor in pos.GetNeighbors())
        {
            if (!neighbor.IsValid(board.Size)) continue;
            var neighborColor = board[neighbor];
            if (neighborColor == opponent)
            {
                var opponentGroup = tempBoard.GetGroup(neighbor);
                var opponentLiberties = tempBoard.CountLiberties(opponentGroup);

                if (opponentLiberties == 1)
                    score += 20.0;
                else if (opponentLiberties == 2)
                    score += 8.0;
            }
            else if (neighborColor == color)
            {
                score += 2.0;
            }
        }

        if (IsEyeShape(tempBoard, pos, color))
        {
            score += 10.0;
        }

        score += _random.NextDouble() * 2.0;

        return score;
    }

    private double GetPositionValue(Position pos, int boardSize)
    {
        if (boardSize == 19)
        {
            return PositionValues[pos.Y, pos.X];
        }
        else if (boardSize == 13)
        {
            int scaledX = (int)((double)pos.X / 12 * 18);
            int scaledY = (int)((double)pos.Y / 12 * 18);
            return PositionValues[scaledY, scaledX];
        }
        else if (boardSize == 9)
        {
            int scaledX = (int)((double)pos.X / 8 * 18);
            int scaledY = (int)((double)pos.Y / 8 * 18);
            return PositionValues[scaledY, scaledX];
        }
        return 5.0;
    }

    private bool IsEyeShape(Board board, Position pos, StoneColor color)
    {
        int friendlyNeighbors = 0;
        int enemyNeighbors = 0;

        foreach (var neighbor in pos.GetNeighbors())
        {
            if (!neighbor.IsValid(board.Size)) continue;
            var c = board[neighbor];
            if (c == color) friendlyNeighbors++;
            else if (c == color.Opponent()) enemyNeighbors++;
        }

        return friendlyNeighbors >= 3 && enemyNeighbors == 0;
    }
}
