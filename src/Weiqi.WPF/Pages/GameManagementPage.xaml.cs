using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Weiqi.Data;
using Weiqi.Data.Models;

namespace Weiqi.WPF.Pages;

public partial class GameManagementPage : Page
{
    private readonly GameRecordRepository _repository;
    private List<GameRecord> _games = new();
    private readonly bool _loadMode;

    public GameManagementPage(bool loadMode)
    {
        InitializeComponent();
        _repository = new GameRecordRepository();
        _loadMode = loadMode;
        LoadGames();
    }

    private void LoadGames()
    {
        try
        {
            _games = _repository.GetAll();
            GamesDataGrid.ItemsSource = _games;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"加载棋谱列表失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void RefreshButton_Click(object sender, RoutedEventArgs e)
    {
        LoadGames();
    }

    private void GamesDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        ViewSelectedGame();
    }

    private void ViewButton_Click(object sender, RoutedEventArgs e)
    {
        ViewSelectedGame();
    }

    private void ViewSelectedGame()
    {
        if (GamesDataGrid.SelectedItem is GameRecord game)
        {
            NavigationService?.Navigate(new ReplayPage(game.Id));
        }
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (GamesDataGrid.SelectedItem is GameRecord game)
        {
            var result = MessageBox.Show(
                $"确定要删除棋谱 \"{game.Name}\" 吗？此操作不可撤销。",
                "确认删除",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _repository.Delete(game.Id);
                    LoadGames();
                    MessageBox.Show("棋谱已删除", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"删除失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
