using System.Windows;
using System.Windows.Controls;
using Weiqi.Core;
using Weiqi.Data;
using Weiqi.Data.Models;

namespace Weiqi.WPF.Pages;

public partial class PatternPage : Page
{
    private readonly PatternRepository _repository;
    private List<Pattern> _patterns = new();
    private Pattern? _selectedPattern;
    private Board? _board;
    private int _currentStepIndex;

    public PatternPage()
    {
        InitializeComponent();
        _repository = new PatternRepository();
        LoadCategories();
        LoadPatterns();
    }

    private void LoadCategories()
    {
        try
        {
            var categories = _repository.GetAllCategories();
            foreach (var category in categories)
            {
                CategoryCombo.Items.Add(new ComboBoxItem { Content = category });
            }
        }
        catch
        {
        }
    }

    private void LoadPatterns(string? category = null)
    {
        try
        {
            if (string.IsNullOrEmpty(category) || category == "全部")
            {
                _patterns = _repository.GetAll();
            }
            else
            {
                _patterns = _repository.GetByCategory(category);
            }

            if (_patterns.Count == 0)
            {
                _patterns = GetSamplePatterns();
            }

            PatternListBox.ItemsSource = _patterns;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"加载定式列表失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            _patterns = GetSamplePatterns();
            PatternListBox.ItemsSource = _patterns;
        }
    }

    private List<Pattern> GetSamplePatterns()
    {
        return new List<Pattern>
        {
            new()
            {
                Id = 1,
                Name = "星位小飞挂",
                Description = "常见的星位挂角方式，黑占星位，白小飞挂",
                Category = "星定式",
                BoardSize = 19,
                CreatedAt = DateTime.Now,
                Moves = new List<PatternMove>
                {
                    new() { MoveNumber = 1, Color = (int)StoneColor.Black, X = 15, Y = 3, Comment = "黑棋占星位" },
                    new() { MoveNumber = 2, Color = (int)StoneColor.White, X = 16, Y = 6, Comment = "白棋小飞挂角" }
                }
            },
            new()
            {
                Id = 2,
                Name = "星位一间低夹",
                Description = "对星位小飞挂的夹击定式",
                Category = "星定式",
                BoardSize = 19,
                CreatedAt = DateTime.Now,
                Moves = new List<PatternMove>
                {
                    new() { MoveNumber = 1, Color = (int)StoneColor.Black, X = 15, Y = 3, Comment = "黑棋占星位" },
                    new() { MoveNumber = 2, Color = (int)StoneColor.White, X = 16, Y = 6, Comment = "白棋小飞挂角" },
                    new() { MoveNumber = 3, Color = (int)StoneColor.Black, X = 13, Y = 5, Comment = "黑棋一间低夹" }
                }
            },
            new()
            {
                Id = 3,
                Name = "小目小飞挂",
                Description = "小目最常见的挂角方式",
                Category = "小目定式",
                BoardSize = 19,
                CreatedAt = DateTime.Now,
                Moves = new List<PatternMove>
                {
                    new() { MoveNumber = 1, Color = (int)StoneColor.Black, X = 15, Y = 2, Comment = "黑棋占小目" },
                    new() { MoveNumber = 2, Color = (int)StoneColor.White, X = 17, Y = 4, Comment = "白棋小飞挂角" }
                }
            },
            new()
            {
                Id = 4,
                Name = "三三定式",
                Description = "三三定式基础型",
                Category = "三三定式",
                BoardSize = 19,
                CreatedAt = DateTime.Now,
                Moves = new List<PatternMove>
                {
                    new() { MoveNumber = 1, Color = (int)StoneColor.Black, X = 16, Y = 2, Comment = "黑棋占三三" },
                    new() { MoveNumber = 2, Color = (int)StoneColor.White, X = 15, Y = 5, Comment = "白棋肩冲" }
                }
            }
        };
    }

    private void CategoryCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (CategoryCombo.SelectedItem is ComboBoxItem item)
        {
            LoadPatterns(item.Content?.ToString());
        }
    }

    private void PatternListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (PatternListBox.SelectedItem is Pattern pattern)
        {
            _selectedPattern = pattern;
            ShowPattern(pattern);
        }
    }

    private void ShowPattern(Pattern pattern)
    {
        PatternNameText.Text = pattern.Name;
        PatternDescText.Text = pattern.Description ?? "暂无描述";

        _board = new Board(pattern.BoardSize);
        BoardCtrl.BoardSize = pattern.BoardSize;
        BoardCtrl.Board = _board;

        StepSlider.Maximum = pattern.Moves.Count;
        StepSlider.Value = 0;
        _currentStepIndex = 0;

        CurrentStepText.Text = "当前: 第 0 手";
        StepCommentText.Text = string.Empty;
        BoardCtrl.LastMovePosition = null;

        BoardCtrl.InvalidateVisual();
    }

    private void GoToStep(int stepIndex)
    {
        if (_selectedPattern == null) return;

        if (stepIndex < 0 || stepIndex > _selectedPattern.Moves.Count) return;

        _board = new Board(_selectedPattern.BoardSize);
        BoardCtrl.Board = _board;

        for (int i = 0; i < stepIndex; i++)
        {
            var move = _selectedPattern.Moves[i];
            var pos = new Position(move.X, move.Y);
            _board.PlaceStone(pos, (StoneColor)move.Color);

            if (i == stepIndex - 1)
            {
                BoardCtrl.LastMovePosition = pos;
            }
        }

        _currentStepIndex = stepIndex;
        StepSlider.Value = stepIndex;

        if (stepIndex > 0)
        {
            var currentMove = _selectedPattern.Moves[stepIndex - 1];
            CurrentStepText.Text = $"当前: 第 {stepIndex} 手 ({((StoneColor)currentMove.Color == StoneColor.Black ? "黑" : "白")})";
            StepCommentText.Text = currentMove.Comment ?? string.Empty;
        }
        else
        {
            CurrentStepText.Text = "当前: 第 0 手";
            StepCommentText.Text = string.Empty;
            BoardCtrl.LastMovePosition = null;
        }

        BoardCtrl.InvalidateVisual();
    }

    private void StepSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        var targetStep = (int)StepSlider.Value;
        if (targetStep != _currentStepIndex)
        {
            GoToStep(targetStep);
        }
    }

    private void FirstButton_Click(object sender, RoutedEventArgs e)
    {
        GoToStep(0);
    }

    private void PrevButton_Click(object sender, RoutedEventArgs e)
    {
        GoToStep(Math.Max(0, _currentStepIndex - 1));
    }

    private void NextButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedPattern != null)
        {
            GoToStep(Math.Min(_selectedPattern.Moves.Count, _currentStepIndex + 1));
        }
    }

    private void LastButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedPattern != null)
        {
            GoToStep(_selectedPattern.Moves.Count);
        }
    }
}
