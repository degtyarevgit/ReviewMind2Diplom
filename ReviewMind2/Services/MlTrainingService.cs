using System;
using System.IO;
using Microsoft.ML;
using Microsoft.ML.Data;
using ReviewMind2.Data;

namespace ReviewMind2.Services;

public static class MlTrainingService
{
    public static void TrainAndSaveModels(string dataPath, string outputDir)
    {
        var mlContext = new MLContext(seed: 42);
        var dataView = mlContext.Data.LoadFromTextFile<ReviewTrainingData>(dataPath, separatorChar: ',', hasHeader: true);

        Console.WriteLine("📊 Обучение модели тональности...");
        TrainAndSave(mlContext, dataView, nameof(ReviewTrainingData.Text), nameof(ReviewTrainingData.Sentiment),
            Path.Combine(outputDir, "sentiment_model.zip"), "Тональность");

        Console.WriteLine("📊 Обучение модели категорий...");
        TrainAndSave(mlContext, dataView, nameof(ReviewTrainingData.Text), nameof(ReviewTrainingData.Category),
            Path.Combine(outputDir, "category_model.zip"), "Категория");
    }

    private static void TrainAndSave(MLContext mlContext, IDataView data, string inputCol, string labelCol, string path, string name)
    {
        try
        {
            var pipeline = mlContext.Transforms.Text.FeaturizeText("Features", inputCol)
                .Append(mlContext.Transforms.Conversion.MapValueToKey(labelCol))
                .Append(mlContext.MulticlassClassification.Trainers.SdcaMaximumEntropy(labelCol, "Features"))
                .Append(mlContext.Transforms.Conversion.MapKeyToValue(labelCol));

            var model = pipeline.Fit(data);

            // 🔥 СОЗДАЁМ МИНИМАЛЬНУЮ СХЕМУ: только входной текст
            var builder = new DataViewSchema.Builder();
            builder.AddColumn(inputCol, TextDataViewType.Instance);
            var schema = builder.ToSchema();

            mlContext.Model.Save(model, schema, path);
            Console.WriteLine($"💾 {name} сохранена: {path}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Ошибка обучения {name}: {ex.Message}");
        }
    }
}