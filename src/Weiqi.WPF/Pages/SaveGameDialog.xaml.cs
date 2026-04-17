using System.Windows;

namespace Weiqi.WPF.Pages;

public partial class SaveGameDialog : Window
{
    public string GameName { get; private set; } = string.Empty;
    public string? BlackPlayer { get; private set; }
    public string? WhitePlayer { get; private set; }
    public string? Notes { get; private set; }

    public SaveGameDialog()
    {
        InitializeComponent();
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        GameName = NameTextBox.Text.Trim();
        if (string.IsNullOrEmpty(GameName))
        {
            MessageBox.Show("请输入棋谱名称", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        BlackPlayer = string.IsNullOrEmpty(BlackPlayerTextBox.Text.Trim()) ? null : BlackPlayerTextBox.Text.Trim();
        WhitePlayer = string.IsNullOrEmpty(WhitePlayerTextBox.Text.Trim()) ? null : WhitePlayerTextBox.Text.Trim();
        Notes = string.IsNullOrEmpty(NotesTextBox.Text.Trim()) ? null : NotesTextBox.Text.Trim();

        DialogResult = true;
        Close();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
