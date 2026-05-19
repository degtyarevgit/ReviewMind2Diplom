using System;
using System.IO;
using ReviewMind2.Services;

// Определяем пути относительно запускаемого приложения
// Приложение стартует из: ...\bin\Debug\net8.0-windows\
// Поднимаемся на 4 уровня вверх до корня решения
string solutionRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));
string dataPath = Path.Combine(solutionRoot, "ReviewMind2", "Data", "training_data.csv");
string modelsDir = Path.Combine(solutionRoot, "ReviewMind2", "MLModels");

Console.WriteLine("🚀 Запуск обучения моделей ML.NET...");
Console.WriteLine($"📁 Путь к данным: {dataPath}");
Console.WriteLine($"💾 Папка для моделей: {modelsDir}\n");

// Проверка наличия обучающих данных
if (!File.Exists(dataPath))
{
    Console.WriteLine("❌ Ошибка: файл training_data.csv не найден!");
    Console.WriteLine("💡 Убедись, что:");
    Console.WriteLine("   1. Файл лежит в ReviewMind2/Data/training_data.csv");
    Console.WriteLine("   2. В его свойствах указано: 'Копировать в выходную папку: Копировать, если новее'");
    Console.WriteLine("\nНажмите любую клавишу для выхода...");
    Console.ReadLine();
    return;
}

try
{
    // Создаём папку для моделей, если её нет
    Directory.CreateDirectory(modelsDir);

    // Запуск обучения
    MlTrainingService.TrainAndSaveModels(dataPath, modelsDir);

    Console.WriteLine("\n✅ Обучение завершено успешно!");
    Console.WriteLine("📌 Файлы моделей появились в: " + modelsDir);
    Console.WriteLine("\n🔧 Следующий шаг (в основном проекте ReviewMind2):");
    Console.WriteLine("   1. Найди папку MLModels в Обозревателе решений");
    Console.WriteLine("   2. Для sentiment_model.zip и category_model.zip:");
    Console.WriteLine("      Свойства → 'Копировать в выходную папку': Копировать, если новее");
}
catch (Exception ex)
{
    Console.WriteLine($"\n❌ Критическая ошибка обучения:");
    Console.WriteLine($"   {ex.Message}");
    Console.WriteLine($"\n📋 Трассировка:\n{ex.StackTrace}");
}

Console.WriteLine("\nНажмите любую клавишу для выхода...");
Console.ReadLine();