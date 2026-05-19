using Microsoft.ML.Data;

namespace ReviewMind2.Data;

// 🔥 ВХОД: только текст!
public class ReviewInput
{
    [LoadColumn(0)]
    public string Text { get; set; } = string.Empty;
}

// 🔥 ВЫХОД: только предсказанная метка
public class SentimentPrediction
{
    [ColumnName("PredictedLabel")]
    public string PredictedSentiment { get; set; } = string.Empty;
}

public class CategoryPrediction
{
    [ColumnName("PredictedLabel")]
    public string PredictedCategory { get; set; } = string.Empty;
}

// 🔥 ОБУЧЕНИЕ: все колонки из CSV
public class ReviewTrainingData
{
    [LoadColumn(0)] public string Text { get; set; } = string.Empty;
    [LoadColumn(1)] public string Sentiment { get; set; } = string.Empty;
    [LoadColumn(2)] public string Category { get; set; } = string.Empty;
}