using System;
using System.IO;
using System.Windows;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ReviewMind2.Data;
using ReviewMind2.Services;
using ReviewMind2.ViewModels;

namespace ReviewMind2;

public partial class App : Application
{
    private IServiceProvider _serviceProvider = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        DispatcherUnhandledException += (s, args) =>
        {
            Debug.WriteLine($"❌ [App] Необработанное исключение: {args.Exception.Message}");
            Debug.WriteLine(args.Exception.StackTrace);
            MessageBox.Show(
                $"Произошла непредвиденная ошибка:\n{args.Exception.Message}\n\n" +
                $"Подробности записаны в отладку.",
                "Ошибка приложения",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            args.Handled = true;
        };

        var services = new ServiceCollection();
        Debug.WriteLine("🔌 [App] Инициализация контейнера зависимостей...");

        // 🗄️ БД
        var dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "reviews.db");
        Debug.WriteLine($"💾 Путь к БД: {dbPath}");
        services.AddDbContext<ReviewDbContext>(options =>
            options.UseSqlite($"Data Source={dbPath}"));

        // 🤖 ML-сервисы анализа
        string modelDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "MLModels");
        string sentimentModelPath = Path.Combine(modelDir, "sentiment_model.zip");
        string categoryModelPath = Path.Combine(modelDir, "category_model.zip");

        if (File.Exists(sentimentModelPath) && File.Exists(categoryModelPath))
        {
            services.AddSingleton<ISentimentService>(sp => new MlSentimentService(sentimentModelPath));
            services.AddSingleton<ICategoryService>(sp => new MlCategoryService(categoryModelPath));
            Debug.WriteLine("✅ Загружены ML-модели для анализа");
        }
        else
        {
            services.AddTransient<ISentimentService, SentimentService>();
            services.AddTransient<ICategoryService, CategoryService>();
            Debug.WriteLine("⚠️ Модели не найдены, используется эвристика");
        }

        // 🔥 1. Сначала IReviewService
        services.AddTransient<IReviewService, ReviewService>();

        // 🔥 2. Затем ISmartRecommendationService с явной фабрикой (разрыв цикла!)
        services.AddTransient<ISmartRecommendationService>(sp =>
            new SmartRecommendationService(() => sp.GetRequiredService<IReviewService>()));

        services.AddTransient<MainViewModel>();

        _serviceProvider = services.BuildServiceProvider();
        Debug.WriteLine("✅ Контейнер зависимостей собран");

        var mainWindow = new MainWindow
        {
            DataContext = _serviceProvider.GetRequiredService<MainViewModel>()
        };
        mainWindow.Show();

        Debug.WriteLine("🚀 Приложение запущено");
    }

    protected override void OnExit(ExitEventArgs e)
    {
        if (_serviceProvider is IDisposable disposable)
        {
            disposable.Dispose();
            Debug.WriteLine("🔌 [App] Контейнер зависимостей освобождён");
        }
        base.OnExit(e);
    }
}