namespace MpkTask8;

internal static class Program
{
    private static int Main(string[] args)
    {
        try
        {
            var source = args.Length > 0
                ? File.ReadAllText(args[0])
                : Console.In.ReadToEnd();
            var syntaxTree = new Parser(source).ParseProgram();
            var compiler = new IlCompiler(syntaxTree);

            Console.WriteLine("Сгенерированные команды IL:");
            foreach (var instruction in compiler.Instructions) Console.WriteLine(instruction);
            Console.WriteLine("Результат выполнения:");
            compiler.Run();
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine($"Ошибка: {error.GetBaseException().Message}");
            return 1;
        }
    }
}
