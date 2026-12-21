using System;
using System.IO;
using SimpleParser;
using SimpleScanner;

public static class Program
{
    public static int Main(string[] args)
    {
        if (args.Length != 1)
        {
            Console.Error.WriteLine("Использование: SimpleCompiler <файл>");
            return 2;
        }

        try
        {
            var source = File.ReadAllText(args[0]);
            var scanner = new Scanner();
            scanner.SetSource(source, 0);
            var parser = new Parser(scanner);
            if (!parser.Parse())
            {
                Console.Error.WriteLine("Программа не распознана");
                return 1;
            }

            Console.WriteLine("Программа распознана");
            return 0;
        }
        catch (LexException error)
        {
            Console.Error.WriteLine("Лексическая ошибка: " + error.Message);
            return 1;
        }
        catch (SyntaxException error)
        {
            Console.Error.WriteLine("Синтаксическая ошибка: " + error.Message);
            return 1;
        }
        catch (IOException error)
        {
            Console.Error.WriteLine("Ошибка чтения файла: " + error.Message);
            return 2;
        }
    }
}
