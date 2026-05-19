using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using ReviewMind2.Models;

namespace ReviewMind2;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        Debug.WriteLine("🔌 [MainWindow] Окно загружено");

        if (DataContext is ViewModels.MainViewModel vm)
        {
            await vm.LoadReviewsCommand.ExecuteAsync(null);
        }
    }

    // Отладочный обработчик: подтверждает, что данные дошли до UI
    private void ReviewsDataGrid_LoadingRow(object sender, DataGridRowEventArgs e)
    {
        if (e.Row.Item is Review review)
        {
            Debug.WriteLine($"📊 [UI] Строка #{review.Id}: \"{review.Text}\" → {review.Sentiment} | {review.Category}");
        }
    }
}