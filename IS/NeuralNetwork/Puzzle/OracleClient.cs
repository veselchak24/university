using System.Diagnostics;

namespace PuzzleExperiment;

/// <summary>Обмен позициями с программой A* предыдущей лабораторной.</summary>
internal sealed class OracleClient : IDisposable
{
    private readonly Process process; // Один процесс обслуживает все запросы.

    /// <summary>Запускает эталонный поиск по указанному пути.</summary>
    public OracleClient(string path)
    {
        var start = new ProcessStartInfo(Path.GetFullPath(path)) // Указываем исполняемый файл.
        {
            UseShellExecute = false, // Перенаправление требует прямого запуска.
            RedirectStandardInput = true, RedirectStandardOutput = true, // Передаём строки по каналам.
            CreateNoWindow = true // Отдельное окно консоли не требуется.
        };
        process = Process.Start(start) ?? throw new IOException("Не удалось запустить A*."); // Запускаем поиск.
    }

    /// <summary>Возвращает длину кратчайшего пути и первый ход.</summary>
    public (int Distance, int Direction) Solve(string state)
    {
        process.StandardInput.WriteLine(state); // Отправляем одну позицию.
        process.StandardInput.Flush(); // Не оставляем запрос в буфере.
        string line = process.StandardOutput.ReadLine() ?? throw new IOException("Процесс A* завершился."); // Ждём ответ.
        string[] fields = line.Split(' '); // Разделяем длину и направление.
        int distance = int.Parse(fields[0]), direction = int.Parse(fields[1]); // Читаем числа.
        if (distance < 0) throw new InvalidOperationException("A* не нашёл путь в пределах лимита: " + state); // Проверяем ответ.
        return (distance, direction); // Передаём результат эксперименту.
    }

    /// <summary>Закрывает вход и освобождает процесс.</summary>
    public void Dispose()
    {
        process.StandardInput.Close(); // Завершаем цикл чтения A*.
        if (!process.WaitForExit(3000)) process.Kill(); // Останавливаем зависший процесс.
        process.Dispose(); // Освобождаем системные ресурсы.
    }
}
