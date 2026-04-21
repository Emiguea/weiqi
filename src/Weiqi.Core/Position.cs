namespace Weiqi.Core;

public readonly struct Position : IEquatable<Position>
{
    public int X { get; }
    public int Y { get; }

    public Position(int x, int y)
    {
        X = x;
        Y = y;
    }

    public bool IsValid(int boardSize)
    {
        return X >= 0 && X < boardSize && Y >= 0 && Y < boardSize;
    }

    public IEnumerable<Position> GetNeighbors()
    {
        yield return new Position(X - 1, Y);
        yield return new Position(X + 1, Y);
        yield return new Position(X, Y - 1);
        yield return new Position(X, Y + 1);
    }

    public bool Equals(Position other)
    {
        return X == other.X && Y == other.Y;
    }

    public override bool Equals(object? obj)
    {
        return obj is Position other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(X, Y);
    }

    public override string ToString()
    {
        return $"({X}, {Y})";
    }

    public static bool operator ==(Position left, Position right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(Position left, Position right)
    {
        return !(left == right);
    }
}
