using Weiqi.Core;

namespace Weiqi.Core;

public static class ZobristHash
{
    private static ulong[,]? _blackTable;
    private static ulong[,]? _whiteTable;
    private static readonly object _lock = new();
    private static bool _initialized = false;

    public static void Initialize(int maxBoardSize = 19)
    {
        if (_initialized) return;

        lock (_lock)
        {
            if (_initialized) return;

            _blackTable = new ulong[maxBoardSize, maxBoardSize];
            _whiteTable = new ulong[maxBoardSize, maxBoardSize];

            var random = new Random(123456789);
            var buffer = new byte[8];

            for (int y = 0; y < maxBoardSize; y++)
            {
                for (int x = 0; x < maxBoardSize; x++)
                {
                    random.NextBytes(buffer);
                    _blackTable[y, x] = BitConverter.ToUInt64(buffer, 0);

                    random.NextBytes(buffer);
                    _whiteTable[y, x] = BitConverter.ToUInt64(buffer, 0);
                }
            }

            _initialized = true;
        }
    }

    public static ulong HashBlack(int x, int y)
    {
        EnsureInitialized();
        return _blackTable![y, x];
    }

    public static ulong HashWhite(int x, int y)
    {
        EnsureInitialized();
        return _whiteTable![y, x];
    }

    public static ulong HashStone(Position pos, StoneColor color)
    {
        return color switch
        {
            StoneColor.Black => HashBlack(pos.X, pos.Y),
            StoneColor.White => HashWhite(pos.X, pos.Y),
            _ => 0
        };
    }

    private static void EnsureInitialized()
    {
        if (!_initialized)
        {
            Initialize();
        }
    }
}
