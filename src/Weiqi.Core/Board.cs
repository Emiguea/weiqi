namespace Weiqi.Core;

public class Board
{
    public int Size { get; }
    private readonly StoneColor[,] _stones;
    private Position? _koPosition;

    public Board(int size = 19)
    {
        Size = size;
        _stones = new StoneColor[size, size];
        _koPosition = null;
    }

    public StoneColor this[Position pos]
    {
        get
        {
            if (!pos.IsValid(Size))
                return StoneColor.None;
            return _stones[pos.Y, pos.X];
        }
        private set
        {
            if (pos.IsValid(Size))
                _stones[pos.Y, pos.X] = value;
        }
    }

    public StoneColor this[int x, int y]
    {
        get => this[new Position(x, y)];
        private set => this[new Position(x, y)] = value;
    }

    public bool CanPlaceStone(Position pos, StoneColor color, out string? reason)
    {
        reason = null;

        if (!pos.IsValid(Size))
        {
            reason = "位置超出棋盘范围";
            return false;
        }

        if (this[pos] != StoneColor.None)
        {
            reason = "该位置已有棋子";
            return false;
        }

        if (_koPosition.HasValue && _koPosition.Value == pos)
        {
            reason = "禁止全局同形（打劫）";
            return false;
        }

        var tempBoard = Clone();
        tempBoard._stones[pos.Y, pos.X] = color;

        var opponentColor = color.Opponent();
        var capturedGroups = new List<List<Position>>();

        foreach (var neighbor in pos.GetNeighbors())
        {
            if (!neighbor.IsValid(Size)) continue;
            if (tempBoard[neighbor] == opponentColor)
            {
                var group = tempBoard.GetGroup(neighbor);
                if (tempBoard.CountLiberties(group) == 0)
                {
                    capturedGroups.Add(group);
                }
            }
        }

        foreach (var group in capturedGroups)
        {
            foreach (var p in group)
            {
                tempBoard._stones[p.Y, p.X] = StoneColor.None;
            }
        }

        var ownGroup = tempBoard.GetGroup(pos);
        if (tempBoard.CountLiberties(ownGroup) == 0)
        {
            reason = "禁止自杀";
            return false;
        }

        return true;
    }

    public List<Position> PlaceStone(Position pos, StoneColor color)
    {
        if (!CanPlaceStone(pos, color, out var reason))
            throw new InvalidOperationException(reason);

        _stones[pos.Y, pos.X] = color;
        _koPosition = null;

        var opponentColor = color.Opponent();
        var capturedStones = new List<Position>();

        foreach (var neighbor in pos.GetNeighbors())
        {
            if (!neighbor.IsValid(Size)) continue;
            if (this[neighbor] == opponentColor)
            {
                var group = GetGroup(neighbor);
                if (CountLiberties(group) == 0)
                {
                    foreach (var p in group)
                    {
                        capturedStones.Add(p);
                        _stones[p.Y, p.X] = StoneColor.None;
                    }
                }
            }
        }

        if (capturedStones.Count == 1)
        {
            var capturedPos = capturedStones[0];
            var newGroup = GetGroup(pos);
            if (newGroup.Count == 1 && CountLiberties(newGroup) == 1)
            {
                _koPosition = capturedPos;
            }
        }

        return capturedStones;
    }

    public List<Position> GetGroup(Position start)
    {
        var color = this[start];
        if (color == StoneColor.None)
            return new List<Position>();

        var group = new List<Position>();
        var visited = new HashSet<Position>();
        var queue = new Queue<Position>();

        queue.Enqueue(start);
        visited.Add(start);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if (this[current] == color)
            {
                group.Add(current);
                foreach (var neighbor in current.GetNeighbors())
                {
                    if (neighbor.IsValid(Size) && !visited.Contains(neighbor))
                    {
                        visited.Add(neighbor);
                        queue.Enqueue(neighbor);
                    }
                }
            }
        }

        return group;
    }

    public int CountLiberties(List<Position> group)
    {
        if (group.Count == 0) return 0;

        var liberties = new HashSet<Position>();
        foreach (var pos in group)
        {
            foreach (var neighbor in pos.GetNeighbors())
            {
                if (neighbor.IsValid(Size) && this[neighbor] == StoneColor.None)
                {
                    liberties.Add(neighbor);
                }
            }
        }
        return liberties.Count;
    }

    public Board Clone()
    {
        var clone = new Board(Size);
        Array.Copy(_stones, clone._stones, _stones.Length);
        clone._koPosition = _koPosition;
        return clone;
    }

    public Position? GetKoPosition() => _koPosition;

    public void SetKoPosition(Position? pos) => _koPosition = pos;
}
