using System.Windows;
using System.Windows.Controls;
using Weiqi.Core;

namespace Weiqi.WPF.Pages;

public partial class GamePage : Page
{
    private readonly ViewModels.GameViewModel _viewModel;
    private readonly bool _isAIGame;

    public GamePage(bool isAIGame)
    {
        InitializeComponent();
        _isAIGame = isAIGame;

        var mode = isAIGame ? ViewModels.GameMode.VsAI : ViewModels.GameMode.TwoPlayer;
        _viewModel = new ViewModels.GameViewModel(19, mode);
        DataContext = _viewModel;

        _viewModel.BoardUpdated += (s, e) => BoardCtrl.InvalidateVisual();
    }

    private void BoardCtrl_PositionClicked(object? sender, Position pos)
    {
        _viewModel.TryMakeMove(pos);
    }

    private void BoardSizeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_viewModel == null || BoardSizeCombo.SelectedIndex < 0) return;

        var sizes = new[] { 19, 13, 9 };
        var selectedSize = sizes[BoardSizeCombo.SelectedIndex];

        if (selectedSize != _viewModel.BoardSize)
        {
            var mode = _isAIGame ? ViewModels.GameMode.VsAI : ViewModels.GameMode.TwoPlayer;
            _viewModel.ResetGame(selectedSize, mode);
            BoardCtrl.BoardSize = selectedSize;
        }
    }

    public void SaveGame()
    {
        var dialog = new SaveGameDialog();
        if (dialog.ShowDialog() == true)
        {
            MessageBox.Show("棋谱已保存！", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        SaveGame();
    }
}
