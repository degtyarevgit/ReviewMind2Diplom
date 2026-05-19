using System;
using System.Linq;

namespace ReviewMind2.Services;

public class SentimentService : ISentimentService
{
    private readonly string[] _positiveWords = { "хорошо", "отлично", "супер", "класс", "благодарю", "рекомендую", "быстро", "удобно", "качественно", "прекрасно", "понравилось", "спасибо" };
    private readonly string[] _negativeWords = { "плохо", "ужасно", "отвратительно", "медленно", "грубо", "сломалось", "не работает", "разочарован", "косяк", "вред", "неудобно", "жалоба", "проблема", "ужас", "кошмар" };

    public string Analyze(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return "Neutral";
        var lowerText = text.ToLowerInvariant();

        int posCount = _positiveWords.Count(w => lowerText.Contains(w));
        int negCount = _negativeWords.Count(w => lowerText.Contains(w));

        if (posCount > negCount) return "Positive";
        if (negCount > posCount) return "Negative";
        return "Neutral";
    }

    public double GetConfidence(string text, string sentiment)
    {
        if (string.IsNullOrWhiteSpace(text)) return 0.0;
        var lowerText = text.ToLowerInvariant();
        int matches = sentiment switch
        {
            "Positive" => _positiveWords.Count(w => lowerText.Contains(w)),
            "Negative" => _negativeWords.Count(w => lowerText.Contains(w)),
            _ => 0
        };
        return Math.Min(1.0, matches * 0.4);
    }
}