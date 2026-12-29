using System;
using SimpleScanner;
using SimpleParser;
using SimpleLang.Visitors;
using LanguageService;
using Newtonsoft.Json;

namespace Task
{
    public abstract class Tool
    {
        public abstract string Process(string source);
        protected static ProgramTree.BlockNode Parse(string source)
        {
            var scanner = new Scanner();
            scanner.SetSource(source, 0);
            var parser = new Parser(scanner);
            if (!parser.Parse()) throw new SyntaxException("Ошибка разбора программы");
            return parser.root;
        }
    }
    public sealed class PrettyPrintTool : Tool
    {
        public override string Process(string source)
        {
            var visitor = new PrettyPrintVisitor();
            Parse(source).Visit(visitor);
            return visitor.Text.ToString();
        }
    }
    public sealed class AnalyzeTool : Tool
    {
        public override string Process(string source)
        {
            var root = Parse(source);
            var service = new LanguageService.LanguageService(root, new SourceText(source));
            return JsonConvert.SerializeObject(service.GetDiagnostics(), Formatting.Indented);
        }
    }
}