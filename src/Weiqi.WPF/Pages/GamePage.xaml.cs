using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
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
        if (_viewModel == null) return;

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

namespace Weiqi.WPF.Converters;

public class StoneColorToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is StoneColor color)
        {
            return color switch
            {
                StoneColor.Black => Brushes.Black,
                StoneColor.White => Brushes.White,
                _ => Brushes.Transparent
            };
        }
        return Brushes.Transparent;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class StoneColorToStringConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is StoneColor color)
        {
            return color switch
            {
                StoneColor.Black => "黑方",
                StoneColor.White => "白方",
                _ => "无"
            };
        }
        return "无";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
