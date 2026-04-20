using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Weiqi.WPF.Pages;

public partial class WelcomePage : Page
{
    public WelcomePage()
    {
        InitializeComponent();
    }

    private void Border_TwoPlayer_Click(object sender, MouseButtonEventArgs e)
    {
        NavigationService?.Navigate(new GamePage(false));
    }

    private void Border_AI_Click(object sender, MouseButtonEventArgs e)
    {
        NavigationService?.Navigate(new GamePage(true));
    }

    private void Border_Games_Click(object sender, MouseButtonEventArgs e)
    {
        NavigationService?.Navigate(new GameManagementPage(false));
    }

    private void Border_Patterns_Click(object sender, MouseButtonEventArgs e)
    {
        NavigationService?.Navigate(new PatternPage());
    }
}
