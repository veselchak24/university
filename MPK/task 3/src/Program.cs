using System.Globalization;
using SimpleScanner;
using ScannerHelper;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var inputFiles = args.Length > 0
    ? args
    : new[] { Path.Combine(AppContext.BaseDirectory, "a.txt") };
var exitCode = 0;

foreach (var fileName in inputFiles)
{
    if (!File.Exists(fileName))
    {
        Console.Error.WriteLine($"Файл не найден: {fileName}");
        exitCode = 1;
        continue;
    }

    Console.WriteLine($"Файл: {fileName}");
    using var input = File.OpenRead(fileName);
    var scanner = new Scanner(input);
    var identifiers = new List<string>();
    long integerSum = 0;
    double realSum = 0;

    while (true)
    {
        var token = (Tok)scanner.yylex();
        if (token == Tok.EOF)
            break;

        Console.WriteLine(scanner.TokToString(token));
        if (token == Tok.ERROR)
            exitCode = 1;

        switch (token)
        {
            case Tok.ID:
                identifiers.Add(scanner.yytext);
                break;
            case Tok.INUM:
                integerSum += scanner.LexValueInt;
                break;
            case Tok.RNUM:
                realSum += scanner.LexValueDouble;
                break;
        }
    }

    if (identifiers.Count == 0)
    {
        Console.WriteLine("Идентификаторы: 0");
    }
    else
    {
        var lengths = identifiers.Select(identifier => identifier.Length).ToArray();
        Console.WriteLine($"Идентификаторы: {identifiers.Count}");
        Console.WriteLine($"Средняя длина: {lengths.Average():F2}");
        Console.WriteLine($"Минимальная длина: {lengths.Min()}");
        Console.WriteLine($"Максимальная длина: {lengths.Max()}");
    }

    Console.WriteLine($"Сумма целых: {integerSum}");
    Console.WriteLine($"Сумма вещественных: {realSum.ToString("G", CultureInfo.InvariantCulture)}");
    Console.WriteLine("Идентификаторы внутри комментариев: " +
        (scanner.CommentIdentifiers.Count == 0
            ? "нет"
            : string.Join(", ", scanner.CommentIdentifiers)));

    foreach (var error in scanner.Errors)
    {
        Console.Error.WriteLine(error);
        exitCode = 1;
    }
}

return exitCode;
