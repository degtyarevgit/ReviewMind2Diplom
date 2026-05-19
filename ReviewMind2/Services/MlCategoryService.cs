using System;
using System.IO;
using Microsoft.ML;
using ReviewMind2.Data;

namespace ReviewMind2.Services;

public class MlCategoryService : ICategoryService, IDisposable
{
    private readonly PredictionEngine<ReviewInput, CategoryPrediction>? _predictor;
    private readonly bool _modelLoaded;
    private bool _disposed = false;

    // 🔹 Расширенные ключевые слова для категорий
    private readonly (string Category, string[] Keywords)[] _rules = new[]
    {
        ("Доставка", new[] { "доставка", "курьер", "привезли", "посылка", "срок", "опоздали", "трэк", "доставили" }),
        ("Поддержка", new[] { "поддержка", "чат", "оператор", "ответили", "звонил", "менеджер", "горячая линия", "сотрудники", "персонал", "консультант", "помогли" }),
        ("Цена", new[] { "цена", "дорого", "дешево", "скидка", "оплата", "возврат денег", "тариф", "стоимость", "платить" }),
        ("Качество", new[] { "сломалось", "брак", "качество", "материал", "работает", "гарантия", "надежность", "дефект", "треснуло" }),
        ("Интерфейс", new[] { "приложение", "сайт", "кнопка", "меню", "интерфейс", "удобно", "глючит", "баг", "тормозит", "не нажимается" })
    };

    public MlCategoryService(string modelPath)
    {
        try
        {
            if (!File.Exists(modelPath))
                throw new FileNotFoundException($"Модель не найдена: {modelPath}");

            var mlContext = new MLContext();
            var model = mlContext.Model.Load(modelPath, out _);
            _predictor = mlContext.Model.CreatePredictionEngine<ReviewInput, CategoryPrediction>(model);
            _modelLoaded = true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"❌ [MlCategoryService] Не удалось загрузить модель: {ex.Message}");
            _predictor = null;
            _modelLoaded = false;
        }
    }

    public string Classify(string text)
    {
        if (!_modelLoaded || _predictor == null)
            return FallbackClassify(text);

        try
        {
            if (string.IsNullOrWhiteSpace(text)) return "Общее";
            var mlPrediction = _predictor.Predict(new ReviewInput { Text = text }).PredictedCategory;

            // 🔹 Контекстная проверка: если модель дала "Общее", но есть явные маркеры — переопределяем
            if (mlPrediction == "Общее")
                return FallbackClassifyWithConfidence(text);

            return mlPrediction;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"⚠️ [MlCategoryService] Ошибка предсказания: {ex.Message}");
            return FallbackClassify(text);
        }
    }

    // 🔹 Уверенная классификация: только если есть явные совпадения
    private string FallbackClassifyWithConfidence(string text)
    {
        var lower = text.ToLowerInvariant();
        var matches = _rules.Where(rule => rule.Keywords.Any(k => lower.Contains(k))).ToList();

        // Если нашли ровно одну категорию — возвращаем её
        if (matches.Count == 1) return matches[0].Category;

        // Если несколько — выбираем по первому совпадению (можно усложнить)
        if (matches.Count > 1) return matches[0].Category;

        return "Общее";
    }

    // 🔹 Базовая эвристика
    private string FallbackClassify(string text)
    {
        var lower = text.ToLowerInvariant();
        foreach (var rule in _rules)
        {
            if (rule.Keywords.Any(k => lower.Contains(k)))
                return rule.Category;
        }
        return "Общее";
    }

    public void Dispose()
    {
        if (!_disposed) { _predictor?.Dispose(); _disposed = true; }
    }
}