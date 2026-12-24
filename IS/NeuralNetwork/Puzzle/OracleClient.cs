using System.Diagnostics;

namespace PuzzleExperiment;

internal sealed class OracleClient : IDisposable
{
    private readonly Process process;

    public OracleClient(string path)
    {
        var start = new ProcessStartInfo(Path.GetFullPath(path))
        {
            UseShellExecute = false,
            RedirectStandardInput = true, RedirectStandardOutput = true,
            CreateNoWindow = true
        };
        process = Process.Start(start) ?? throw new IOException("Не удалось запустить A*.");
    }

    public (int Distance, int Direction) Solve(string state)
    {
        process.StandardInput.WriteLine(state);
        process.StandardInput.Flush();
        string line = process.StandardOutput.ReadLine() ?? throw new IOException("Процесс A* завершился.");
        string[] fields = line.Split(' ');
        int distance = int.Parse(fields[0]), direction = int.Parse(fields[1]);
        if (distance < 0) throw new InvalidOperationException("A* не нашёл путь в пределах лимита: " + state);
        return (distance, direction);
    }

    public void Dispose()
    {
        process.StandardInput.Close();
        if (!process.WaitForExit(3000)) process.Kill();
        process.Dispose();
    }
}
