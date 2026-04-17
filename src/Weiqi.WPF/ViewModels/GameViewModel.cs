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

    public bool CanMakeMove => !IsAIThinking && !IsAITurn;
    public bool IsAITurn => _gameMode == GameMode.VsAI && CurrentPlayer == _aiColor;

    public ICommand UndoCommand { get; }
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

        UndoCommand = new RelayCommand(Undo, _ => _game.CanUndo() && CanMakeMove);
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
            BoardUpdated?.Invoke(this, EventArgs.Empty);
        };

        game.GameEnded += (s, e) =>
        {
            StatusMessage = "游戏结束！双方弃权";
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

    private void Undo()
    {
        if (!_game.CanUndo()) return;

        _game.Undo();

        if (_gameMode == GameMode.VsAI && _game.MoveCount > 0)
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
        OnPropertyChanged(nameof(CanMakeMove));
        OnPropertyChanged(nameof(IsAITurn));

        UpdateStatus();
    }

    private void UpdateStatus()
    {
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
