using System.Linq;

namespace ReviewMind2.Services;

public class CategoryService : ICategoryService
{
    private readonly (string Category, string[] Keywords)[] _rules = new[]
    {
        ("Доставка", new[] { "доставка", "курьер", "привезли", "посылка", "срок", "опоздали", "трэк" }),
        ("Поддержка", new[] { "поддержка", "чат", "оператор", "ответили", "звонил", "менеджер", "горячая линия" }),
        ("Цена", new[] { "цена", "дорого", "дешево", "скидка", "оплата", "возврат денег", "тариф" }),
        ("Качество", new[] { "сломалось", "брак", "качество", "материал", "работает", "гарантия", "надежность" }),
        ("Интерфейс", new[] { "приложение", "сайт", "кнопка", "меню", "интерфейс", "удобно", "глючит", "баг" })
    };

    public string Classify(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return "Общее";
        var lowerText = text.ToLowerInvariant();

        foreach (var rule in _rules)
        {
            if (rule.Keywords.Any(k => lowerText.Contains(k)))
                return rule.Category;
        }
        return "Общее";
    }
}