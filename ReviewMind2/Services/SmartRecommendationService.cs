using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ReviewMind2.Models;

namespace ReviewMind2.Services;

public class SmartRecommendationService : ISmartRecommendationService
{
    private readonly Func<IReviewService> _reviewServiceFactory;
    private IReviewService ReviewService => _reviewServiceFactory();

    private readonly Dictionary<string, string> _templates = new()
    {
        ["Доставка,Negative"] = "📦 Проверить логистических партнеров, оптимизировать маршруты, добавить трекинг.",
        ["Доставка,Positive"] = "✅ Поддерживать текущие стандарты доставки, поощрить курьеров.",
        ["Поддержка,Negative"] = "🎧 Увеличить штат операторов, внедрить чат-бота для типовых запросов.",
        ["Поддержка,Positive"] = "✅ Поощрить сотрудников поддержки, распространить лучшие практики.",
        ["Цена,Negative"] = "💰 Провести анализ конкурентов, рассмотреть гибкие тарифы или программу лояльности.",
        ["Цена,Positive"] = "✅ Поддерживать текущую ценовую политику, коммуницировать ценность.",
        ["Качество,Negative"] = "🔍 Усилить входной контроль, пересмотреть поставщиков, обновить гарантийные условия.",
        ["Качество,Positive"] = "✅ Поддерживать стандарты качества, делиться кейсами успеха.",
        ["Интерфейс,Negative"] = "💻 Провести UX-аудит, собрать фидбек от тест-группы, приоритизировать баг-фиксы.",
        ["Интерфейс,Positive"] = "✅ Продолжать улучшать интерфейс на основе пользовательских метрик.",
        ["Общее,Neutral"] = "📋 Провести детальный анализ отзыва, связаться с клиентом для уточнения."
    };

    // 🔥 ИСПРАВЛЕНИЕ: теперь храним не просто слова, а "проблемные действия" для каждой категории
    private readonly Dictionary<string, string[]> _problemActions = new()
    {
        ["Доставка"] = new[] { "опоздал", "задержался", "медленно", "потеряли", "повредили", "не привезли", "не доставили", "опаздывает" },
        ["Поддержка"] = new[] { "не ответил", "грубил", "долго", "не помог", "хамил", "игнорировал", "не решил", "послали" },
        ["Цена"] = new[] { "дорого", "переплата", "скрытые", "неадекватная", "завышена", "обман", "дополнительно" },
        ["Качество"] = new[] { "брак", "сломалось", "не работает", "треснуло", "дефект", "ржавый", "поцарапан" },
        ["Интерфейс"] = new[] { "глючит", "не нажимается", "тормозит", "неудобно", "запутано", "вылетает", "зависает" }
    };

    // 🔥 Отдельно — сущности, к которым применяются действия (для контекста)
    private readonly Dictionary<string, string[]> _problemEntities = new()
    {
        ["Доставка"] = new[] { "курьер", "доставка", "заказ", "посылка", "срок" },
        ["Поддержка"] = new[] { "оператор", "поддержка", "чат", "менеджер", "сотрудник" },
        ["Цена"] = new[] { "цена", "стоимость", "оплата", "тариф", "сумма" },
        ["Качество"] = new[] { "товар", "качество", "материал", "изделие", "упаковка" },
        ["Интерфейс"] = new[] { "сайт", "приложение", "кнопка", "меню", "интерфейс" }
    };

    public SmartRecommendationService(Func<IReviewService> reviewServiceFactory)
    {
        _reviewServiceFactory = reviewServiceFactory;
    }

    public async Task<string> GenerateAsync(string text, string sentiment, string category)
    {
        if (sentiment == "Positive")
            return _templates.GetValueOrDefault($"{category},Positive", "✅ Поддерживать текущие стандарты.");

        if (sentiment == "Negative")
        {
            var similar = await FindSimilarReviewsAsync(text, category);
            if (similar.Any())
            {
                var successfulActions = similar
                    .Where(r => !string.IsNullOrEmpty(r.Recommendation) &&
                                r.Recommendation != "📋 Провести детальный анализ отзыва, связаться с клиентом для уточнения претензии.")
                    .Select(r => r.Recommendation!)
                    .GroupBy(x => x)
                    .OrderByDescending(g => g.Count())
                    .FirstOrDefault()?.Key;

                if (!string.IsNullOrEmpty(successfulActions))
                    return $"🔍 На основе похожих отзывов: {successfulActions}";
            }
        }

        var baseRecommendation = _templates.GetValueOrDefault($"{category},{sentiment}", "📋 Провести детальный анализ отзыва.");
        var specificProblem = ExtractSpecificProblem(text, category);

        if (!string.IsNullOrEmpty(specificProblem))
            return $"{baseRecommendation} Особое внимание: {specificProblem}.";

        return baseRecommendation;
    }

    private async Task<IEnumerable<Review>> FindSimilarReviewsAsync(string text, string category)
    {
        var all = await ReviewService.GetAllAsync();

        var textWords = text.ToLower()
            .Split(' ', '.', ',', '!', '?', ';', ':')
            .Where(w => w.Length > 4)
            .ToHashSet();

        return all
            .Where(r => r.Category == category && r.Sentiment == "Negative")
            .Select(r => new { Review = r, Score = CalculateSimilarity(r.Text, textWords) })
            .Where(x => x.Score >= 2)
            .OrderByDescending(x => x.Score)
            .Take(3)
            .Select(x => x.Review)
            .ToList();
    }

    private int CalculateSimilarity(string reviewText, HashSet<string> targetWords)
    {
        var reviewWords = reviewText.ToLower()
            .Split(' ', '.', ',', '!', '?', ';', ':')
            .Where(w => w.Length > 4)
            .ToHashSet();

        return targetWords.Count(w => reviewWords.Contains(w));
    }

    // 🔥 🔥 🔥 ИСПРАВЛЕННЫЙ МЕТОД: извлекаем "действие + сущность", а не просто слово
    private string? ExtractSpecificProblem(string text, string category)
    {
        var lower = text.ToLower();

        // 1️⃣ Ищем проблемное ДЕЙСТВИЕ (глагол/прилагательное)
        string? foundAction = null;
        if (_problemActions.TryGetValue(category, out var actions))
        {
            foundAction = actions.FirstOrDefault(action => lower.Contains(action));
        }

        if (string.IsNullOrEmpty(foundAction))
            return null; // Нет явного проблемного действия → не добавляем контекст

        // 2️⃣ Ищем сущность, к которой относится действие (для контекста)
        string? foundEntity = null;
        if (_problemEntities.TryGetValue(category, out var entities))
        {
            foundEntity = entities.FirstOrDefault(entity => lower.Contains(entity));
        }

        // 3️⃣ Формируем читаемую фразу
        if (!string.IsNullOrEmpty(foundEntity))
            return $"проблема: {foundEntity} {foundAction}";
        else
            return $"проблема: {foundAction}";
    }
}