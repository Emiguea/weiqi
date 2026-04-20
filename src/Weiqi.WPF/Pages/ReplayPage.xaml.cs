using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Weiqi.Core;
using Weiqi.Data;
using Weiqi.Data.Models;

namespace Weiqi.WPF.Pages;

public partial class ReplayPage : Page
{
    private readonly GameRecordRepository _repository;
    private GameRecord? _gameRecord;
    private Board? _board;
    private int _currentMoveIndex;
    private readonly DispatcherTimer _playTimer;
    private bool _isPlaying;
    private int _boardSize = 19;
    private readonly List<Move> _moves = new();
    private readonly int[] _speeds = { 1500, 800, 400 };

    public ReplayPage()
    {
        InitializeComponent();
        _repository = new GameRecordRepository();
        _playTimer = new DispatcherTimer();
        _playTimer.Tick += PlayTimer_Tick;
        UpdatePlaySpeed();
    }

    public ReplayPage(int gameId) : this()
    {
        LoadGame(gameId);
    }

    private void LoadGame(int gameId)
    {
        try
        {
            _gameRecord = _repository.GetById(gameId);
            if (_gameRecord == null)
            {
                MessageBox.Show("无法加载棋谱", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            _boardSize = _gameRecord.BoardSize;
            BoardCtrl.BoardSize = _boardSize;

            GameNameText.Text = _gameRecord.Name;
            var info = $"棋盘: {_gameRecord.BoardSize}路";
            if (!string.IsNullOrEmpty(_gameRecord.BlackPlayer))
                info += $" | 黑: {_gameRecord.BlackPlayer}";
            if (!string.IsNullOrEmpty(_gameRecord.WhitePlayer))
                info += $" | 白: {_gameRecord.WhitePlayer}";
            GameInfoText.Text = info;

            _moves.Clear();
            foreach (var moveRecord in _gameRecord.Moves)
            {
                if (moveRecord.IsPass)
                {
                    _moves.Add(Move.CreatePass((StoneColor)moveRecord.Color, moveRecord.MoveNumber));
                }
                else if (moveRecord.X.HasValue && moveRecord.Y.HasValue)
                {
                    _moves.Add(Move.CreateStone(
                        (StoneColor)moveRecord.Color,
                        new Position(moveRecord.X.Value, moveRecord.Y.Value),
                        moveRecord.MoveNumber));
                }
            }

            MoveSlider.Maximum = _moves.Count;
            MoveSlider.Value = 0;
            TotalMoveText.Text = _moves.Count.ToString();
            CurrentMoveText.Text = "0";

            ResetToStart();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"加载棋谱失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ResetToStart()
    {
        _board = new Board(_boardSize);
        _currentMoveIndex = 0;
        BoardCtrl.Board = _board;
        BoardCtrl.LastMovePosition = null;
        CurrentMoveText.Text = "0";
        MoveSlider.Value = 0;
    }

    private void PlayTimer_Tick(object? sender, EventArgs e)
    {
        if (_currentMoveIndex < _moves.Count)
        {
            GoToMove(_currentMoveIndex + 1);
        }
        else
        {
            StopPlay();
        }
    }

    private void GoToMove(int moveIndex)
    {
        if (moveIndex < 0 || moveIndex > _moves.Count) return;

        if (moveIndex < _currentMoveIndex)
        {
            ResetToStart();
        }

        while (_currentMoveIndex < moveIndex)
        {
            var move = _moves[_currentMoveIndex];
            if (!move.IsPass && move.Position.HasValue)
            {
                _board!.PlaceStone(move.Position.Value, move.Color);
                BoardCtrl.LastMovePosition = move.Position.Value;
            }
            _currentMoveIndex++;
        }

        BoardCtrl.InvalidateVisual();
        CurrentMoveText.Text = _currentMoveIndex.ToString();
        MoveSlider.Value = _currentMoveIndex;
    }

    private void StartPlay()
    {
        if (_currentMoveIndex >= _moves.Count)
        {
            ResetToStart();
        }
        _isPlaying = true;
        PlayPauseButton.Content = "⏸";
        _playTimer.Start();
    }

    private void StopPlay()
    {
        _isPlaying = false;
        PlayPauseButton.Content = "▶";
        _playTimer.Stop();
    }

    private void UpdatePlaySpeed()
    {
        var index = Math.Clamp(SpeedCombo.SelectedIndex, 0, _speeds.Length - 1);
        _playTimer.Interval = TimeSpan.FromMilliseconds(_speeds[index]);
    }

    private void FirstButton_Click(object sender, RoutedEventArgs e)
    {
        StopPlay();
        ResetToStart();
    }

    private void PrevButton_Click(object sender, RoutedEventArgs e)
    {
        StopPlay();
        GoToMove(Math.Max(0, _currentMoveIndex - 1));
    }

    private void PlayPauseButton_Click(object sender, RoutedEventArgs e)
    {
        if (_isPlaying)
            StopPlay();
        else
            StartPlay();
    }

    private void NextButton_Click(object sender, RoutedEventArgs e)
    {
        StopPlay();
        GoToMove(Math.Min(_moves.Count, _currentMoveIndex + 1));
    }

    private void LastButton_Click(object sender, RoutedEventArgs e)
    {
        StopPlay();
        GoToMove(_moves.Count);
    }

    private void MoveSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        var targetIndex = (int)MoveSlider.Value;
        if (targetIndex != _currentMoveIndex)
        {
            StopPlay();
            GoToMove(targetIndex);
        }
    }

    private void SpeedCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        UpdatePlaySpeed();
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        StopPlay();
        if (NavigationService.CanGoBack)
        {
            NavigationService.GoBack();
        }
        else
        {
            NavigationService?.Navigate(new GameManagementPage(false));
        }
    }
}
