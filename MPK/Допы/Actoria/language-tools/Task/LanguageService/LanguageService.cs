using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using ProgramTree;

namespace LanguageService
{
    public class LanguageService : ILanguageService
    {
        private readonly SourceText text;
        private readonly SemanticModel model;
        private readonly DiagnosticsProvider diagnostics;
        private static readonly HashSet<string> Keywords = new HashSet<string>(
            "actor receive case send spawn self become stop module import export supervise strategy child restart try catch fn let if then else type match and or not".Split(' '));

        public LanguageService(BlockNode root, SourceText text)
        {
            this.text = text;
            model = new SemanticModel(root, text);
            diagnostics = new DiagnosticsProvider(model, text);
        }
        public Diagnostic[] GetDiagnostics() => diagnostics.GetAllDiagnostics();

        public HoverResult GetHover(Position p)
        {
            var symbol = model.SymbolAt(p);
            if (symbol == null) return null;
            int start = text.OffsetOf(symbol.DeclarationRange.Start);
            int end = start;
            while (end < text.Text.Length && text.Text[end] != ';' && text.Text[end] != '\n' && text.Text[end] != '}') end++;
            int declarationStart = start;
            while (declarationStart > 0 && char.IsWhiteSpace(text.Text[declarationStart - 1])) declarationStart--;
            if (declarationStart >= 3 && text.Text.Substring(declarationStart - 3, 3) == "let") declarationStart -= 3;
            else if (declarationStart >= 5 && text.Text.Substring(declarationStart - 5, 5) == "actor") declarationStart -= 5;
            return new HoverResult(text.Text.Substring(declarationStart, end - declarationStart).Trim(),
                symbol.DeclarationRange);
        }
        public Location GetDefinition(Position p)
        {
            var symbol = model.SymbolAt(p);
            return symbol == null ? null : new Location("file:///document", symbol.DeclarationRange);
        }
        public Location[] GetReferences(Position p, bool includeDeclaration)
        {
            var all = model.References(model.SymbolAt(p));
            return includeDeclaration ? all : all.Skip(1).ToArray();
        }
        public CompletionItem[] GetCompletion(Position p) => model.VisibleSymbols(p)
            .Select(s => new CompletionItem(s.Name, s.Kind.ToString().ToLowerInvariant())).ToArray();
        public DocumentSymbol[] GetDocumentSymbols() => model.Declarations
            .Select(s => new DocumentSymbol(s.Name, s.Kind.ToString().ToLowerInvariant(), s.DeclarationRange)).ToArray();

        public WorkspaceEdit Rename(Position p, string newName)
        {
            if (string.IsNullOrEmpty(newName) || !Regex.IsMatch(newName, @"^[A-Za-z_][A-Za-z0-9_]*$") || Keywords.Contains(newName))
                return null;
            var symbol = model.SymbolAt(p);
            if (symbol == null) return null;
            if (symbol.Name == newName) return new WorkspaceEdit();
            if (model.WouldCapture(symbol, newName)) return null;
            var locations = model.References(symbol);
            foreach (var location in locations)
                if (model.VisibleSymbols(location.Range.Start).Any(s => s != symbol && s.Name == newName))
                    return null;
            return new WorkspaceEdit(locations.Select(l => new TextEdit(l.Range, newName)).ToArray());
        }
        public CodeAction[] GetCodeActions(Range r, Diagnostic[] diags)
        {
            int start = text.OffsetOf(r.Start), end = text.OffsetOf(r.End);
            var actions = new List<CodeAction>();
            foreach (var d in diags.Where(d => d.Code == "undefined-variable"))
            {
                int a = text.OffsetOf(d.Range.Start), b = text.OffsetOf(d.Range.End);
                if (a > end || b < start) continue;
                string name = text.Slice(d.Range);
                var insertion = new Range(new Position(0, 0), new Position(0, 0));
                actions.Add(new CodeAction("Объявить " + name,
                    new WorkspaceEdit(new[] { new TextEdit(insertion, "let " + name + " = 0;\n") })));
            }
            return actions.ToArray();
        }
    }
}