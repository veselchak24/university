using System;
using System.IO;
using SimpleScanner;
using SimpleParser;
using SimpleLang.Visitors;

namespace SimpleCompiler
{
    public class SimpleCompilerMain
    {
        public static int Main(string[] args)
        {
            try
            {
                string source = File.ReadAllText(args.Length > 0 ? args[0] : "a.txt");
                var scanner = new Scanner();
                scanner.SetSource(source, 0);
                var parser = new Parser(scanner);
                if (!parser.Parse()) return 1;
                var generator = new GenCodeVisitor();
                parser.root.Visit(generator);
                generator.EndProgram();
                if (args.Length > 1 && args[1] == "--trace") generator.PrintCommands();
                generator.RunProgram();
                return 0;
            }
            catch (Exception e) when (e is IOException || e is LexException ||
                e is SyntaxException || e is InvalidOperationException || e is NotSupportedException ||
                e is DivideByZeroException)
            {
                Console.Error.WriteLine(e.Message);
                return 1;
            }
        }
    }
}