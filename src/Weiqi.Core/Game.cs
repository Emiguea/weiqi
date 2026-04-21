namespace Weiqi.Core;

public class Game
{
    public const int MaxUndoRequestsPerPlayer = 2;

    public int BoardSize { get; }
    public Board Board { get; private set; }
    public StoneColor CurrentPlayer { get; private set; }
    public int MoveCount { get; private set; }
    public int BlackCaptures { get; private set; }
    public int WhiteCaptures { get; private set; }
    public bool IsGameOver { get; private set; }
    public int ConsecutivePasses { get; private set; }

    public int BlackUndoRemaining { get; private set; }
    public int WhiteUndoRemaining { get; private set; }
    public StoneColor? UndoRequester { get; private set; }
    public bool IsUndoRequestPending => UndoRequester.HasValue;

    private readonly Stack<GameState> _history;

    public event EventHandler? BoardChanged;
    public event EventHandler? GameEnded;
    public event EventHandler? PlayerChanged;
    public event EventHandler? UndoRequested;
    public event EventHandler? UndoRequestAccepted;
    public event EventHandler? UndoRequestRejected;
    public event EventHandler? UndoRemainingChanged;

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
        BlackUndoRemaining = MaxUndoRequestsPerPlayer;
        WhiteUndoRemaining = MaxUndoRequestsPerPlayer;
        UndoRequester = null;
        _history = new Stack<GameState>();
    }

    public int GetUndoRemaining(StoneColor player)
    {
        return player switch
        {
            StoneColor.Black => BlackUndoRemaining,
            StoneColor.White => WhiteUndoRemaining,
            _ => 0
        };
    }

    public bool CanRequestUndo(StoneColor player)
    {
        if (IsGameOver) return false;
        if (IsUndoRequestPending) return false;
        if (GetUndoRemaining(player) <= 0) return false;
        if (!CanUndo()) return false;

        return true;
    }

    public bool RequestUndo(StoneColor requester)
    {
        if (!CanRequestUndo(requester))
            return false;

        UndoRequester = requester;
        OnUndoRequested();
        return true;
    }

    public bool CanAcceptUndo(StoneColor responder)
    {
        if (!IsUndoRequestPending) return false;
        if (responder == UndoRequester) return false;
        return true;
    }

    public bool AcceptUndo(StoneColor responder)
    {
        if (!CanAcceptUndo(responder))
            return false;

        var requester = UndoRequester.Value;

        if (requester == StoneColor.Black)
            BlackUndoRemaining--;
        else
            WhiteUndoRemaining--;

        UndoRequester = null;

        int stepsToUndo = 2;
        for (int i = 0; i < stepsToUndo && CanUndo(); i++)
        {
            PerformUndo();
        }

        OnUndoRemainingChanged();
        OnUndoRequestAccepted();

        return true;
    }

    public bool CanRejectUndo(StoneColor responder)
    {
        if (!IsUndoRequestPending) return false;
        if (responder == UndoRequester) return false;
        return true;
    }

    public bool RejectUndo(StoneColor responder)
    {
        if (!CanRejectUndo(responder))
            return false;

        UndoRequester = null;
        OnUndoRequestRejected();
        return true;
    }

    public void CancelUndoRequest(StoneColor requester)
    {
        if (UndoRequester == requester)
        {
            UndoRequester = null;
            OnUndoRequestRejected();
        }
    }

    public bool CanDirectUndo(StoneColor player)
    {
        if (IsGameOver) return false;
        if (IsUndoRequestPending) return false;
        if (GetUndoRemaining(player) <= 0) return false;
        if (!CanUndo()) return false;
        return true;
    }

    public bool DirectUndo(StoneColor player)
    {
        if (!CanDirectUndo(player))
            return false;

        if (player == StoneColor.Black)
            BlackUndoRemaining--;
        else
            WhiteUndoRemaining--;

        int stepsToUndo = 2;
        for (int i = 0; i < stepsToUndo && CanUndo(); i++)
        {
            PerformUndo();
        }

        OnUndoRemainingChanged();
        return true;
    }

    private void PerformUndo()
    {
        if (!CanUndo()) return;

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
    }

    public bool TryMakeMove(Position pos, out string? errorMessage)
    {
        errorMessage = null;

        if (IsGameOver)
        {
            errorMessage = "游戏已结束";
            return false;
        }

        if (IsUndoRequestPending)
        {
            errorMessage = "有待处理的悔棋请求";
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

        if (IsUndoRequestPending)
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
        return false;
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
        BlackUndoRemaining = MaxUndoRequestsPerPlayer;
        WhiteUndoRemaining = MaxUndoRequestsPerPlayer;
        UndoRequester = null;
        _history.Clear();

        OnBoardChanged();
        OnPlayerChanged();
        OnUndoRemainingChanged();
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

    protected virtual void OnUndoRequested()
    {
        UndoRequested?.Invoke(this, EventArgs.Empty);
    }

    protected virtual void OnUndoRequestAccepted()
    {
        UndoRequestAccepted?.Invoke(this, EventArgs.Empty);
    }

    protected virtual void OnUndoRequestRejected()
    {
        UndoRequestRejected?.Invoke(this, EventArgs.Empty);
    }

    protected virtual void OnUndoRemainingChanged()
    {
        UndoRemainingChanged?.Invoke(this, EventArgs.Empty);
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
