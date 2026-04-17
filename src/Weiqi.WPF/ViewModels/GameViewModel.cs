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
    private readonly IGoAI? _ai;
    private StoneColor _aiColor;
    private GameMode _gameMode;
    private bool _canEditBoard;

    public int BoardSize => _game.BoardSize;
    public Board Board => _game.Board;

    public StoneColor CurrentPlayer => _game.CurrentPlayer;

    public int BlackCaptures => _game.BlackCaptures;
    public int WhiteCaptures => _game.WhiteCaptures;
    public int MoveCount => _game.MoveCount;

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

    public GameMode GameMode
    {
        get => _gameMode;
        set
        {
            SetProperty(ref _gameMode, value);
            OnPropertyChanged(nameof(CanMakeMove));
        }
    }

    public bool CanEditBoard
    {
        get => _canEditBoard;
        set
        {
            SetProperty(ref _canEditBoard, value);
            OnPropertyChanged(nameof(CanMakeMove));
        }
    }

    public bool CanMakeMove => !IsAIThinking && !IsAITurn && CanEditBoard;

    public bool IsAITurn => GameMode == GameMode.VsAI && CurrentPlayer == _aiColor;

    public ICommand NewGameCommand { get; }
    public ICommand UndoCommand { get; }
    public ICommand PassCommand { get; }
    public ICommand ResetCommand { get; }

    public event EventHandler? BoardUpdated;

    public GameViewModel(int boardSize = 19, GameMode mode = GameMode.TwoPlayer)
    {
        _game = new Game(boardSize);
        _gameMode = mode;
        _canEditBoard = true;

        if (mode == GameMode.VsAI)
        {
            _ai = new GreedyAI();
            _aiColor = StoneColor.White;
        }

        NewGameCommand = new RelayCommand<int?>(NewGame);
        UndoCommand = new RelayCommand(Undo, _ => _game.CanUndo() && CanMakeMove);
        PassCommand = new RelayCommand(Pass, _ => CanMakeMove);
        ResetCommand = new RelayCommand(Reset);

        UpdateStatus();

        _game.PlayerChanged += (s, e) =>
        {
            OnPropertyChanged(nameof(CurrentPlayer));
            OnPropertyChanged(nameof(CanMakeMove));
            OnPropertyChanged(nameof(IsAITurn));
            UpdateStatus();

            if (IsAITurn && GameMode == GameMode.VsAI)
            {
                MakeAIMove();
            }
        };

        _game.BoardChanged += (s, e) =>
        {
            OnPropertyChanged(nameof(Board));
            OnPropertyChanged(nameof(BlackCaptures));
            OnPropertyChanged(nameof(WhiteCaptures));
            OnPropertyChanged(nameof(MoveCount));
            BoardUpdated?.Invoke(this, EventArgs.Empty);
        };

        _game.GameEnded += (s, e) =>
        {
            StatusMessage = "游戏结束！双方弃权，开始数子";
            CanEditBoard = false;
        };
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

        await Task.Delay(300);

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

    private void Undo()
    {
        if (!_game.CanUndo()) return;

        _game.Undo();

        if (GameMode == GameMode.VsAI && _game.MoveCount > 0)
        {
            _game.Undo();
        }

        LastMove = null;
        UpdateStatus();
    }

    private void Pass()
    {
        _game.Pass();
        LastMove = null;
    }

    private void NewGame(int? boardSize)
    {
        var size = boardSize ?? BoardSize;
        ResetGame(size, GameMode);
    }

    private void Reset()
    {
        ResetGame(BoardSize, GameMode);
    }

    public void ResetGame(int boardSize, GameMode mode)
    {
        _game = new Game(boardSize);
        _gameMode = mode;
        _canEditBoard = true;
        _lastMove = null;
        _isAIThinking = false;

        if (mode == GameMode.VsAI)
        {
            _aiColor = StoneColor.White;
        }

        OnPropertyChanged(nameof(Board));
        OnPropertyChanged(nameof(BoardSize));
        OnPropertyChanged(nameof(CurrentPlayer));
        OnPropertyChanged(nameof(BlackCaptures));
        OnPropertyChanged(nameof(WhiteCaptures));
        OnPropertyChanged(nameof(MoveCount));
        OnPropertyChanged(nameof(CanMakeMove));
        OnPropertyChanged(nameof(IsAITurn));

        UpdateStatus();

        _game.PlayerChanged += (s, e) =>
        {
            OnPropertyChanged(nameof(CurrentPlayer));
            OnPropertyChanged(nameof(CanMakeMove));
            OnPropertyChanged(nameof(IsAITurn));
            UpdateStatus();

            if (IsAITurn && GameMode == GameMode.VsAI)
            {
                MakeAIMove();
            }
        };

        _game.BoardChanged += (s, e) =>
        {
            OnPropertyChanged(nameof(Board));
            OnPropertyChanged(nameof(BlackCaptures));
            OnPropertyChanged(nameof(WhiteCaptures));
            OnPropertyChanged(nameof(MoveCount));
            BoardUpdated?.Invoke(this, EventArgs.Empty);
        };
    }

    private void UpdateStatus()
    {
        if (string.IsNullOrEmpty(_statusMessage) || _statusMessage?.StartsWith("AI") == true)
        {
            var playerName = CurrentPlayer == StoneColor.Black ? "黑方" : "白方";
            StatusMessage = $"{playerName} 落子（第 {MoveCount + 1} 手）";
        }
    }

    public void LoadFromMoves(List<Move> moves, int boardSize)
    {
        _game = new Game(boardSize);
        _canEditBoard = false;
        _lastMove = null;

        foreach (var move in moves)
        {
            if (move.IsPass)
            {
                _game.Pass();
            }
            else if (move.Position.HasValue)
            {
                _game.TryMakeMove(move.Position.Value, out _);
                _lastMove = move.Position.Value;
            }
        }

        OnPropertyChanged(nameof(Board));
        OnPropertyChanged(nameof(BoardSize));
        OnPropertyChanged(nameof(CurrentPlayer));
        OnPropertyChanged(nameof(BlackCaptures));
        OnPropertyChanged(nameof(WhiteCaptures));
        OnPropertyChanged(nameof(MoveCount));
        OnPropertyChanged(nameof(CanEditBoard));

        StatusMessage = $"已加载棋谱，共 {_game.MoveCount} 手";
    }

    public List<Move> GetMoveHistory()
    {
        return new List<Move>();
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

public class RelayCommand<T> : ICommand
{
    private readonly Action<T?> _execute;
    private readonly Predicate<T?>? _canExecute;

    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    public RelayCommand(Action<T?> execute, Predicate<T?>? canExecute = null)
    {
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecute = canExecute;
    }

    public bool CanExecute(object? parameter)
    {
        if (_canExecute == null) return true;
        if (parameter == null && typeof(T).IsValueType)
            return _canExecute(default);
        return _canExecute((T?)parameter);
    }

    public void Execute(object? parameter)
    {
        if (parameter == null && typeof(T).IsValueType)
            _execute(default);
        else
            _execute((T?)parameter);
    }
}
