using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== СИНХРОННОЕ ВЫПОЛНЕНИЕ ===");
        RunSynchronousProcessing();

        Console.WriteLine("\n=== АСИНХРОННОЕ ВЫПОЛНЕНИЕ ===");
        RunAsynchronousProcessing().Wait();

        Console.WriteLine("\n=== СРАВНЕНИЕ ПРОИЗВОДИТЕЛЬНОСТИ ===");
        ComparePerformance().Wait();
    }

    static string ProcessData(string dataName)
    {
        Console.WriteLine($"[Синхронно] Начало обработки: {dataName}");

        Thread.Sleep(3000);

        string result = $"Обработка '{dataName}' завершена";
        Console.WriteLine($"[Синхронно] {result}");

        return result;
    }

    static async Task<string> ProcessDataAsync(string dataName)
    {
        Console.WriteLine($"[Асинхронно] Начало обработки: {dataName}");

        await Task.Delay(3000);

        string result = $"Обработка '{dataName}' завершена";
        Console.WriteLine($"[Асинхронно] {result}");

        return result;
    }

    static void RunSynchronousProcessing()
    {
        var stopwatch = Stopwatch.StartNew();

        string[] dataNames = { "Файл 1", "Файл 2", "Файл 3" };

        foreach (string dataName in dataNames)
        {
            string result = ProcessData(dataName);
        }

        stopwatch.Stop();
        Console.WriteLine($"\nСинхронная обработка завершена за: {stopwatch.Elapsed.TotalSeconds:F2} секунд");
    }

    static async Task RunAsynchronousProcessing()
    {
        var stopwatch = Stopwatch.StartNew();

        string[] dataNames = { "Файл 1", "Файл 2", "Файл 3" };

        Task<string>[] tasks = new Task<string>[dataNames.Length];

        for (int i = 0; i < dataNames.Length; i++)
        {
            tasks[i] = ProcessDataAsync(dataNames[i]);
        }

        Console.WriteLine("Все задачи запущены, ожидаем завершения...");

        string[] results = await Task.WhenAll(tasks);

        stopwatch.Stop();

        Console.WriteLine("\nРезультаты асинхронной обработки:");
        foreach (string result in results)
        {
            Console.WriteLine($"  - {result}");
        }

        Console.WriteLine($"\nАсинхронная обработка завершена за: {stopwatch.Elapsed.TotalSeconds:F2} секунд");
    }

    static async Task ComparePerformance()
    {
        Console.WriteLine("\nЗапускаем сравнение производительности...");

        var syncStopwatch = Stopwatch.StartNew();
        SyncTest();
        syncStopwatch.Stop();

        var asyncStopwatch = Stopwatch.StartNew();
        await AsyncTest();
        asyncStopwatch.Stop();

        Console.WriteLine("\n=== РЕЗУЛЬТАТЫ СРАВНЕНИЯ ===");
        Console.WriteLine($"Синхронное выполнение: {syncStopwatch.Elapsed.TotalSeconds:F2} секунд");
        Console.WriteLine($"Асинхронное выполнение: {asyncStopwatch.Elapsed.TotalSeconds:F2} секунд");
        Console.WriteLine($"Выигрыш в производительности: {syncStopwatch.Elapsed.TotalSeconds / asyncStopwatch.Elapsed.TotalSeconds:F2}x");
    }

    static void SyncTest()
    {
        ProcessData("Тест 1");
        ProcessData("Тест 2");
        ProcessData("Тест 3");
    }

    static async Task AsyncTest()
    {
        var task1 = ProcessDataAsync("Тест 1");
        var task2 = ProcessDataAsync("Тест 2");
        var task3 = ProcessDataAsync("Тест 3");

        await Task.WhenAll(task1, task2, task3);
    }
}