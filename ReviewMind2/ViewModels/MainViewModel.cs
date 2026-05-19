using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ReviewMind2.Models;
using ReviewMind2.Services;

namespace ReviewMind2.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IReviewService _reviewService;

    [ObservableProperty]
    private ObservableCollection<Review> _reviews = new();

    [ObservableProperty]
    private string _newReviewText = string.Empty;

    [ObservableProperty]
    private string _statusMessage = "✅ Система готова к работе";

    public MainViewModel(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    [RelayCommand]
    private async Task LoadReviewsAsync()
    {
        try
        {
            Debug.WriteLine("🔄 [LoadReviews] Загрузка из БД...");
            Reviews.Clear();
            var data = await _reviewService.GetAllAsync();
            foreach (var review in data) Reviews.Add(review);
            StatusMessage = $"📊 Загружено {Reviews.Count} отзывов из базы";
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"❌ [LoadReviews] Ошибка: {ex.Message}");
            StatusMessage = $"❌ Ошибка загрузки: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task AddReviewAsync()
    {
        if (string.IsNullOrWhiteSpace(NewReviewText)) return;
        try
        {
            var review = new Review { Text = NewReviewText.Trim(), CreatedAt = DateTime.UtcNow };
            await _reviewService.AddAsync(review);
            Reviews.Insert(0, review);
            NewReviewText = string.Empty;
            StatusMessage = $"✅ Отзыв добавлен и проанализирован (всего: {Reviews.Count})";
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"❌ [AddReview] Ошибка: {ex.Message}");
            StatusMessage = $"❌ Ошибка: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task DeleteReviewAsync(Review review)
    {
        if (review == null) return;
        try
        {
            bool success = await _reviewService.DeleteAsync(review.Id);
            if (success)
            {
                Reviews.Remove(review);
                StatusMessage = $"🗑️ Отзыв #{review.Id} удален";
            }
            else
            {
                StatusMessage = "⚠️ Не удалось удалить отзыв";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"❌ Ошибка удаления: {ex.Message}";
        }
    }

    // 🔥 Команда полной очистки с подтверждением
    [RelayCommand]
    private async Task ClearAllReviewsAsync()
    {
        var result = MessageBox.Show(
            "Вы уверены, что хотите удалить ВСЕ отзывы?\nСчётчик ID будет сброшен до 1.",
            "⚠️ Подтверждение удаления",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (result == MessageBoxResult.No) return;

        try
        {
            await _reviewService.ClearAllAndResetIdAsync();
            Reviews.Clear();
            StatusMessage = "🗑️ Все отзывы удалены. ID сброшен до 1";
            Debug.WriteLine("✅ [ClearAll] Таблица очищена и ID сброшен");
        }
        catch (Exception ex)
        {
            StatusMessage = $"❌ Ошибка очистки: {ex.Message}";
        }
    }
}