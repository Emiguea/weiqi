using System.Windows.Input;
using Weiqi.Core;
using Weiqi.Core.AI;

namespace Weiqi.WPF.ViewModels;

public enum GameMode
{
    TwoPlayer,
    VsAI
}

public class GameViewModel : ViewModelBase
{
    private Game _game;
    private Position? _lastMove;
    private string? _statusMessage;
    private bool _isAIThinking;
    private readonly GreedyAI? _ai;
    private StoneColor _aiColor;
    private GameMode _gameMode;

    public int BoardSize => _game.BoardSize;
    public Board Board => _game.Board;
    public StoneColor CurrentPlayer => _game.CurrentPlayer;
    public int BlackCaptures => _game.BlackCaptures;
    public int WhiteCaptures => _game.WhiteCaptures;
    public int MoveCount => _game.MoveCount;

    public int BlackUndoRemaining => _game.BlackUndoRemaining;
    public int WhiteUndoRemaining => _game.WhiteUndoRemaining;
    public bool IsUndoRequestPending => _game.IsUndoRequestPending;
    public StoneColor? UndoRequester => _game.UndoRequester;

    public bool CanRequestUndoNow
    {
        get
        {
            if (_gameMode == GameMode.VsAI)
            {
                return _game.CanDirectUndo(StoneColor.Black);
            }
            else
            {
                return _game.CanRequestUndo(CurrentPlayer);
            }
        }
    }

    public bool CanAcceptUndoNow
    {
        get
        {
            if (_gameMode == GameMode.VsAI)
                return false;
            return _game.CanAcceptUndo(CurrentPlayer);
        }
    }

    public bool CanRejectUndoNow
    {
        get
        {
            if (_gameMode == GameMode.VsAI)
                return false;
            return _game.CanRejectUndo(CurrentPlayer);
        }
    }

    public bool CanCancelUndoNow => IsUndoRequestPending && UndoRequester == CurrentPlayer;

    public bool CanMakeMove => !IsAIThinking && !IsAITurn && !IsUndoRequestPending;
    public bool IsAITurn => _gameMode == GameMode.VsAI && CurrentPlayer == _aiColor;

    public Position? LastMove
    {
        get => _lastMove;
        set => SetProperty(ref _lastMove, value);
    }

    public string? StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public bool IsAIThinking
    {
        get => _isAIThinking;
        set
        {
            SetProperty(ref _isAIThinking, value);
            OnPropertyChanged(nameof(CanMakeMove));
        }
    }

    public ICommand RequestUndoCommand { get; }
    public ICommand AcceptUndoCommand { get; }
    public ICommand RejectUndoCommand { get; }
    public ICommand CancelUndoCommand { get; }
    public ICommand PassCommand { get; }
    public ICommand ResetCommand { get; }

    public event EventHandler? BoardUpdated;

    public GameViewModel(int boardSize = 19, GameMode mode = GameMode.TwoPlayer)
    {
        _gameMode = mode;
        _aiColor = StoneColor.White;

        if (mode == GameMode.VsAI)
        {
            _ai = new GreedyAI();
        }

        RequestUndoCommand = new RelayCommand(RequestUndo, _ => CanRequestUndoNow);
        AcceptUndoCommand = new RelayCommand(AcceptUndo, _ => CanAcceptUndoNow);
        RejectUndoCommand = new RelayCommand(RejectUndo, _ => CanRejectUndoNow);
        CancelUndoCommand = new RelayCommand(CancelUndo, _ => CanCancelUndoNow);
        PassCommand = new RelayCommand(Pass, _ => CanMakeMove);
        ResetCommand = new RelayCommand(Reset);

        _game = CreateGame(boardSize);
        UpdateStatus();
    }

    private Game CreateGame(int boardSize)
    {
        var game = new Game(boardSize);

        game.PlayerChanged += (s, e) =>
        {
            OnPropertyChanged(nameof(CurrentPlayer));
            OnPropertyChanged(nameof(CanMakeMove));
            OnPropertyChanged(nameof(IsAITurn));
            OnPropertyChanged(nameof(CanRequestUndoNow));
            OnPropertyChanged(nameof(CanAcceptUndoNow));
            OnPropertyChanged(nameof(CanRejectUndoNow));
            OnPropertyChanged(nameof(CanCancelUndoNow));
            UpdateStatus();

            if (IsAITurn && _gameMode == GameMode.VsAI)
            {
                MakeAIMove();
            }
        };

        game.BoardChanged += (s, e) =>
        {
            OnPropertyChanged(nameof(Board));
            OnPropertyChanged(nameof(BlackCaptures));
            OnPropertyChanged(nameof(WhiteCaptures));
            OnPropertyChanged(nameof(MoveCount));
            OnPropertyChanged(nameof(CanRequestUndoNow));
            BoardUpdated?.Invoke(this, EventArgs.Empty);
        };

        game.GameEnded += (s, e) =>
        {
            StatusMessage = "游戏结束！双方弃权";
        };

        game.UndoRequested += (s, e) =>
        {
            OnPropertyChanged(nameof(IsUndoRequestPending));
            OnPropertyChanged(nameof(UndoRequester));
            OnPropertyChanged(nameof(CanRequestUndoNow));
            OnPropertyChanged(nameof(CanAcceptUndoNow));
            OnPropertyChanged(nameof(CanRejectUndoNow));
            OnPropertyChanged(nameof(CanCancelUndoNow));
            OnPropertyChanged(nameof(CanMakeMove));

            var requesterName = game.UndoRequester == StoneColor.Black ? "黑方" : "白方";
            StatusMessage = $"{requesterName} 请求悔棋，请选择同意或拒绝";
        };

        game.UndoRequestAccepted += (s, e) =>
        {
            OnPropertyChanged(nameof(IsUndoRequestPending));
            OnPropertyChanged(nameof(UndoRequester));
            OnPropertyChanged(nameof(BlackUndoRemaining));
            OnPropertyChanged(nameof(WhiteUndoRemaining));
            OnPropertyChanged(nameof(CanRequestUndoNow));
            OnPropertyChanged(nameof(CanAcceptUndoNow));
            OnPropertyChanged(nameof(CanRejectUndoNow));
            OnPropertyChanged(nameof(CanCancelUndoNow));
            OnPropertyChanged(nameof(CanMakeMove));

            LastMove = null;
            StatusMessage = "悔棋已同意";
        };

        game.UndoRequestRejected += (s, e) =>
        {
            OnPropertyChanged(nameof(IsUndoRequestPending));
            OnPropertyChanged(nameof(UndoRequester));
            OnPropertyChanged(nameof(CanRequestUndoNow));
            OnPropertyChanged(nameof(CanAcceptUndoNow));
            OnPropertyChanged(nameof(CanRejectUndoNow));
            OnPropertyChanged(nameof(CanCancelUndoNow));
            OnPropertyChanged(nameof(CanMakeMove));

            StatusMessage = "悔棋被拒绝";
        };

        game.UndoRemainingChanged += (s, e) =>
        {
            OnPropertyChanged(nameof(BlackUndoRemaining));
            OnPropertyChanged(nameof(WhiteUndoRemaining));
            OnPropertyChanged(nameof(CanRequestUndoNow));
        };

        return game;
    }

    public void TryMakeMove(Position pos)
    {
        if (!CanMakeMove) return;

        if (_game.TryMakeMove(pos, out var error))
        {
            LastMove = pos;
        }
        else
        {
            StatusMessage = error;
        }
    }

    private async void MakeAIMove()
    {
        if (_ai == null) return;

        IsAIThinking = true;
        StatusMessage = "AI 思考中...";

        await Task.Delay(200);

        var aiMove = _ai.GetNextMove(_game.Board, _aiColor);

        if (aiMove.HasValue)
        {
            if (_game.TryMakeMove(aiMove.Value, out _))
            {
                LastMove = aiMove.Value;
            }
        }
        else
        {
            _game.Pass();
        }

        IsAIThinking = false;
    }

    private void RequestUndo()
    {
        if (_gameMode == GameMode.VsAI)
        {
            bool wasAITurn = CurrentPlayer == _aiColor;

            if (_game.DirectUndo(StoneColor.Black))
            {
                if (wasAITurn && _game.CanDirectUndo(StoneColor.Black))
                {
                    _game.DirectUndo(StoneColor.Black);
                }

                LastMove = null;
                StatusMessage = $"已悔棋，剩余 {_game.BlackUndoRemaining} 次机会";
            }
        }
        else
        {
            if (_game.RequestUndo(CurrentPlayer))
            {
                StatusMessage = "已发送悔棋请求，等待对方同意...";
            }
            else
            {
                StatusMessage = "无法请求悔棋";
            }
        }
    }

    private void AcceptUndo()
    {
        _game.AcceptUndo(CurrentPlayer);
    }

    private void RejectUndo()
    {
        _game.RejectUndo(CurrentPlayer);
    }

    private void CancelUndo()
    {
        if (UndoRequester.HasValue)
        {
            _game.CancelUndoRequest(UndoRequester.Value);
            StatusMessage = "已取消悔棋请求";
        }
    }

    private void Pass()
    {
        _game.Pass();
        LastMove = null;
    }

    private void Reset()
    {
        ResetGame(BoardSize, _gameMode);
    }

    public void ResetGame(int boardSize, GameMode mode)
    {
        _gameMode = mode;
        _lastMove = null;
        _isAIThinking = false;

        _game = CreateGame(boardSize);

        OnPropertyChanged(nameof(Board));
        OnPropertyChanged(nameof(BoardSize));
        OnPropertyChanged(nameof(CurrentPlayer));
        OnPropertyChanged(nameof(BlackCaptures));
        OnPropertyChanged(nameof(WhiteCaptures));
        OnPropertyChanged(nameof(MoveCount));
        OnPropertyChanged(nameof(BlackUndoRemaining));
        OnPropertyChanged(nameof(WhiteUndoRemaining));
        OnPropertyChanged(nameof(IsUndoRequestPending));
        OnPropertyChanged(nameof(UndoRequester));
        OnPropertyChanged(nameof(CanMakeMove));
        OnPropertyChanged(nameof(IsAITurn));
        OnPropertyChanged(nameof(CanRequestUndoNow));
        OnPropertyChanged(nameof(CanAcceptUndoNow));
        OnPropertyChanged(nameof(CanRejectUndoNow));
        OnPropertyChanged(nameof(CanCancelUndoNow));

        UpdateStatus();
    }

    private void UpdateStatus()
    {
        if (IsUndoRequestPending)
            return;

        if (string.IsNullOrEmpty(_statusMessage) || _statusMessage?.StartsWith("AI") == true)
        {
            var playerName = CurrentPlayer == StoneColor.Black ? "黑方" : "白方";
            StatusMessage = $"{playerName} 落子（第 {MoveCount + 1} 手）";
        }
    }
}

public class RelayCommand : ICommand
{
    private readonly Action<object?> _execute;
    private readonly Predicate<object?>? _canExecute;

    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    public RelayCommand(Action<object?> execute, Predicate<object?>? canExecute = null)
    {
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecute = canExecute;
    }

    public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;
    public void Execute(object? parameter) => _execute(parameter);
}
