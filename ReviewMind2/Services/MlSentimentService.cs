using System;
using System.IO;
using Microsoft.ML;
using ReviewMind2.Data;

namespace ReviewMind2.Services;

public class MlSentimentService : ISentimentService, IDisposable
{
    private readonly PredictionEngine<ReviewInput, SentimentPrediction>? _predictor;
    private readonly bool _modelLoaded;
    private bool _disposed = false;

    public MlSentimentService(string modelPath)
    {
        try
        {
            if (!File.Exists(modelPath))
                throw new FileNotFoundException($"Модель не найдена: {modelPath}");

            var mlContext = new MLContext();
            var model = mlContext.Model.Load(modelPath, out _);
            _predictor = mlContext.Model.CreatePredictionEngine<ReviewInput, SentimentPrediction>(model);
            _modelLoaded = true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"❌ [MlSentimentService] Не удалось загрузить модель: {ex.Message}");
            _predictor = null;
            _modelLoaded = false;
        }
    }

    public string Analyze(string text)
    {
        if (!_modelLoaded || _predictor == null)
            return FallbackAnalyze(text);

        try
        {
            if (string.IsNullOrWhiteSpace(text)) return "Neutral";
            var mlPrediction = _predictor.Predict(new ReviewInput { Text = text }).PredictedSentiment;

            // 🔹 Контекстная пост-обработка
            return ApplyContextCorrection(text, mlPrediction);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"⚠️ [MlSentimentService] Ошибка предсказания: {ex.Message}");
            return FallbackAnalyze(text);
        }
    }

    // 🔹 Умная коррекция на основе лингвистических паттернов
    private string ApplyContextCorrection(string text, string mlPrediction)
    {
        var lower = text.ToLowerInvariant();

        // 🎯 Паттерн: "не [позитив]" → скорее негатив или нейтраль
        if (lower.Contains("не отлично") || lower.Contains("не хорошо") || lower.Contains("не шикарно"))
            return "Negative";

        // 🎯 Паттерн: "не [негатив]" → скорее нейтраль
        if ((lower.Contains("не плохо") || lower.Contains("не ужасно")) && mlPrediction == "Negative")
            return "Neutral";

        // 🎯 Паттерн: смягчающие конструкции + отсутствие явных позитивных маркеров
        if ((lower.Contains("вроде") || lower.Contains("мне кажется") || lower.Contains("не могу сказать"))
            && !lower.Contains("отлично") && !lower.Contains("прекрасно") && !lower.Contains("шикарно"))
        {
            return mlPrediction == "Negative" ? "Neutral" : mlPrediction;
        }

        // 🎯 Паттерн: явные усилители негатива
        if (lower.Contains("ужасно") || lower.Contains("кошмар") || lower.Contains("катастрофа") || lower.Contains("отвратительно"))
            return "Negative";

        // 🎯 Паттерн: явные усилители позитива
        if (lower.Contains("восхитительно") || lower.Contains("превосходно") || lower.Contains("идеально") || lower.Contains("безупречно"))
            return "Positive";

        return mlPrediction;
    }

    public double GetConfidence(string text, string sentiment)
    {
        if (!_modelLoaded || _predictor == null) return 0.5;
        try { return 0.85; }
        catch { return 0.5; }
    }

    // 🔹 Надёжная эвристика
    private string FallbackAnalyze(string text)
    {
        var lower = text.ToLowerInvariant();

        if (lower.Contains("ужасно") || lower.Contains("плохо") || lower.Contains("не понравилось") ||
            lower.Contains("заторможенные") || lower.Contains("не очень") || lower.Contains("проблема") ||
            lower.Contains("кошмар") || lower.Contains("отвратительно"))
            return "Negative";

        if (lower.Contains("отлично") || lower.Contains("хорошо") || lower.Contains("шикарная") ||
            lower.Contains("спасибо") || lower.Contains("прекрасно") || lower.Contains("молодец") ||
            lower.Contains("восхитительно") || lower.Contains("превосходно"))
            return "Positive";

        return "Neutral";
    }

    public void Dispose()
    {
        if (!_disposed) { _predictor?.Dispose(); _disposed = true; }
    }
}