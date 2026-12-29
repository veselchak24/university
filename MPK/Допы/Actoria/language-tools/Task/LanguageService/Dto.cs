using System;
using System.Collections.Generic;
using LanguageService;

namespace LanguageService
{
    public enum DiagnosticSeverity { Error, Warning, Info }

    public class Diagnostic
    {
        public Range Range;
        public string Code;
        public string Message;
        public DiagnosticSeverity Severity;

        public Diagnostic(Range range, string code, string message, DiagnosticSeverity severity)
        {
            Range = range;
            Code = code;
            Message = message;
            Severity = severity;
        }
    }

    public class HoverResult
    {
        public string Text;
        public Range Range;

        public HoverResult(string text, Range range)
        {
            Text = text;
            Range = range;
        }
    }

    public class CompletionItem
    {
        public string Label;
        public string Kind;

        public CompletionItem(string label, string kind)
        {
            Label = label;
            Kind = kind;
        }
    }

    public class DocumentSymbol
    {
        public string Name;
        public string Kind;
        public Range Range;

        public DocumentSymbol(string name, string kind, Range range)
        {
            Name = name;
            Kind = kind;
            Range = range;
        }
    }

    public class TextEdit
    {
        public Range Range;
        public string NewText;

        public TextEdit(Range range, string newText)
        {
            Range = range;
            NewText = newText;
        }
    }

    public class WorkspaceEdit
    {
        public TextEdit[] Edits;

        public WorkspaceEdit() { Edits = new TextEdit[0]; }

        public WorkspaceEdit(TextEdit[] edits)
        {
            Edits = edits;
        }
    }

    public class CodeAction
    {
        public string Title;
        public WorkspaceEdit Edit;

        public CodeAction(string title, WorkspaceEdit edit)
        {
            Title = title;
            Edit = edit;
        }
    }
}