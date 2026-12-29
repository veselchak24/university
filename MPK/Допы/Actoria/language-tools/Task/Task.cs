using SimpleParser;
using System;
using System.IO;
using Task;

namespace SimpleCompiler
{
    public class SimpleCompilerMain
    {
        public static int Main(string[] args)
        {
            try
            {
                string source = File.ReadAllText(args.Length > 0 ? args[0] : "a.txt");
                Tool tool = args.Length > 1 && args[1] == "--format" ? new PrettyPrintTool() : new AnalyzeTool();
                Console.WriteLine(tool.Process(source));
                return 0;
            }
            catch (Exception e) when (e is IOException || e is LexException || e is SyntaxException)
            {
                Console.Error.WriteLine(e.Message);
                return 1;
            }
        }
    }
}