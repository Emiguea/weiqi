namespace Weiqi.Core;

public class Game
{
    public int BoardSize { get; }
    public Board Board { get; private set; }
    public StoneColor CurrentPlayer { get; private set; }
    public int MoveCount { get; private set; }
    public int BlackCaptures { get; private set; }
    public int WhiteCaptures { get; private set; }
    public bool IsGameOver { get; private set; }
    public int ConsecutivePasses { get; private set; }

    private readonly Stack<GameState> _history;

    public event EventHandler? BoardChanged;
    public event EventHandler? GameEnded;
    public event EventHandler? PlayerChanged;

    public Game(int boardSize = 19)
    {
        BoardSize = boardSize;
        Board = new Board(boardSize);
        CurrentPlayer = StoneColor.Black;
        MoveCount = 0;
        BlackCaptures = 0;
        WhiteCaptures = 0;
        IsGameOver = false;
        ConsecutivePasses = 0;
        _history = new Stack<GameState>();
    }

    public bool TryMakeMove(Position pos, out string? errorMessage)
    {
        errorMessage = null;

        if (IsGameOver)
        {
            errorMessage = "游戏已结束";
            return false;
        }

        if (!Board.CanPlaceStone(pos, CurrentPlayer, out var reason))
        {
            errorMessage = reason;
            return false;
        }

        SaveCurrentState();

        var captured = Board.PlaceStone(pos, CurrentPlayer);

        if (CurrentPlayer == StoneColor.Black)
            WhiteCaptures += captured.Count;
        else
            BlackCaptures += captured.Count;

        MoveCount++;
        ConsecutivePasses = 0;

        CurrentPlayer = CurrentPlayer.Opponent();
        OnPlayerChanged();
        OnBoardChanged();

        return true;
    }

    public bool Pass()
    {
        if (IsGameOver)
            return false;

        SaveCurrentState();

        ConsecutivePasses++;
        MoveCount++;

        if (ConsecutivePasses >= 2)
        {
            IsGameOver = true;
            OnGameEnded();
            return true;
        }

        CurrentPlayer = CurrentPlayer.Opponent();
        OnPlayerChanged();
        OnBoardChanged();

        return true;
    }

    public bool CanUndo()
    {
        return _history.Count > 0;
    }

    public bool Undo()
    {
        if (!CanUndo())
            return false;

        var state = _history.Pop();

        Board = state.Board;
        CurrentPlayer = state.CurrentPlayer;
        MoveCount = state.MoveCount;
        BlackCaptures = state.BlackCaptures;
        WhiteCaptures = state.WhiteCaptures;
        IsGameOver = state.IsGameOver;
        ConsecutivePasses = state.ConsecutivePasses;

        OnBoardChanged();
        OnPlayerChanged();

        return true;
    }

    public void Reset()
    {
        Board = new Board(BoardSize);
        CurrentPlayer = StoneColor.Black;
        MoveCount = 0;
        BlackCaptures = 0;
        WhiteCaptures = 0;
        IsGameOver = false;
        ConsecutivePasses = 0;
        _history.Clear();

        OnBoardChanged();
        OnPlayerChanged();
    }

    private void SaveCurrentState()
    {
        _history.Push(new GameState
        {
            Board = Board.Clone(),
            CurrentPlayer = CurrentPlayer,
            MoveCount = MoveCount,
            BlackCaptures = BlackCaptures,
            WhiteCaptures = WhiteCaptures,
            IsGameOver = IsGameOver,
            ConsecutivePasses = ConsecutivePasses
        });
    }

    protected virtual void OnBoardChanged()
    {
        BoardChanged?.Invoke(this, EventArgs.Empty);
    }

    protected virtual void OnGameEnded()
    {
        GameEnded?.Invoke(this, EventArgs.Empty);
    }

    protected virtual void OnPlayerChanged()
    {
        PlayerChanged?.Invoke(this, EventArgs.Empty);
    }

    private class GameState
    {
        public Board Board { get; set; } = null!;
        public StoneColor CurrentPlayer { get; set; }
        public int MoveCount { get; set; }
        public int BlackCaptures { get; set; }
        public int WhiteCaptures { get; set; }
        public bool IsGameOver { get; set; }
        public int ConsecutivePasses { get; set; }
    }
}
