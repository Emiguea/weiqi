using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using Weiqi.WPF.Pages;

namespace Weiqi.WPF;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        MainFrame.Navigate(new WelcomePage());
    }

    private void MenuItem_NewTwoPlayerGame_Click(object sender, RoutedEventArgs e)
    {
        MainFrame.Navigate(new GamePage(false));
    }

    private void MenuItem_NewAIGame_Click(object sender, RoutedEventArgs e)
    {
        MainFrame.Navigate(new GamePage(true));
    }

    private void MenuItem_SaveGame_Click(object sender, RoutedEventArgs e)
    {
        if (MainFrame.Content is GamePage gamePage)
        {
            gamePage.SaveGame();
        }
        else
        {
            MessageBox.Show("请先开始一局游戏", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void MenuItem_LoadGame_Click(object sender, RoutedEventArgs e)
    {
        MainFrame.Navigate(new GameManagementPage(true));
    }

    private void MenuItem_ManageGames_Click(object sender, RoutedEventArgs e)
    {
        MainFrame.Navigate(new GameManagementPage(false));
    }

    private void MenuItem_ReplayGame_Click(object sender, RoutedEventArgs e)
    {
        MainFrame.Navigate(new ReplayPage());
    }

    private void MenuItem_PatternLibrary_Click(object sender, RoutedEventArgs e)
    {
        MainFrame.Navigate(new PatternPage());
    }

    private void MenuItem_Exit_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
