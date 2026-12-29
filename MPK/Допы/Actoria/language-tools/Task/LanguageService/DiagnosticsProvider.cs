using System;
using System.Collections.Generic;
using System.Linq;
using ProgramTree;

namespace LanguageService
{
    public class DiagnosticsProvider
    {
        private readonly SourceText text;
        private readonly SemanticModel model;
        public DiagnosticsProvider(BlockNode root, SourceText text) : this(new SemanticModel(root, text), text) { }
        public DiagnosticsProvider(SemanticModel model, SourceText text) { this.model = model; this.text = text; }

        public Diagnostic[] GetAllDiagnostics()
        {
            var result = new List<Diagnostic>();
            foreach (var item in model.Undefined)
                result.Add(new Diagnostic(item.range, "undefined-variable", "Необъявленная переменная " + item.name, DiagnosticSeverity.Error));
            foreach (var symbol in model.Duplicates)
                result.Add(new Diagnostic(symbol.DeclarationRange, "duplicate-declaration", "Повторное объявление " + symbol.Name, DiagnosticSeverity.Error));
            foreach (var symbol in model.Declarations)
                if (symbol.Kind == SymbolKind.Variable && model.References(symbol).Length == 1)
                    {
                    result.Add(new Diagnostic(symbol.DeclarationRange, "unused-variable", "Переменная не используется: " + symbol.Name, DiagnosticSeverity.Warning));
                    result.Add(new Diagnostic(symbol.DeclarationRange, "assign-never-read", "Значение не прочитано: " + symbol.Name, DiagnosticSeverity.Info));
                }
            foreach (var range in model.MagicNumbers)
                result.Add(new Diagnostic(range, "magic-number", "Число вне инициализации let", DiagnosticSeverity.Info));
            foreach (var range in model.ComplexExpressions)
                result.Add(new Diagnostic(range, "complex-expression", "Сложное выражение", DiagnosticSeverity.Info));
            AddSourceDiagnostics(result);
            return result.OrderBy(d => text.OffsetOf(d.Range.Start)).ToArray();
        }

        private void AddSourceDiagnostics(List<Diagnostic> result)
        {
            // Count braces outside strings and comments using the source scanner.
            int depth = 0;
            for (int i = 0; i < text.Text.Length; i++)
            {
                char c = text.Text[i];
                if (c == '%') { while (i < text.Text.Length && text.Text[i] != '\n') i++; continue; }
                if (c == '"')
                {
                    while (++i < text.Text.Length && text.Text[i] != '"')
                        if (text.Text[i] == '\\') i++;
                    continue;
                }
                if (c == '{' && i + 1 < text.Text.Length && text.Text[i + 1] == '-')
                {
                    int nesting = 1; i += 2;
                    while (i < text.Text.Length && nesting > 0)
                    {
                        if (i + 1 < text.Text.Length && text.Text[i] == '{' && text.Text[i + 1] == '-') { nesting++; i += 2; }
                        else if (i + 1 < text.Text.Length && text.Text[i] == '-' && text.Text[i + 1] == '}') { nesting--; i += 2; }
                        else i++;
                    }
                    i--; continue;
                }
                if (c == '{' && ++depth > 3)
                    result.Add(new Diagnostic(text.Span(i, i + 1), "deep-nesting", "Глубокая вложенность блоков", DiagnosticSeverity.Info));
                if (c == '}') depth--;
            }
        }
    }
}