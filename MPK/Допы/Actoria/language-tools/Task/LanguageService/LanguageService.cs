using System;
using System.Collections.Generic;
using ProgramTree;
using SimpleLang.Visitors;

namespace LanguageService
{
    public class LanguageService : ILanguageService
    {
        private readonly BlockNode root;
        private readonly SourceText text;
        private readonly SemanticModel model;
        private readonly DiagnosticsProvider diagnostics;

        public LanguageService(BlockNode root, SourceText text)
        {
            this.root = root;
            this.text = text;
            model = new SemanticModel(root, text);
            diagnostics = new DiagnosticsProvider(root, text);
        }

        public Diagnostic[] GetDiagnostics()
        {
            throw new NotImplementedException();
        }

        public HoverResult GetHover(Position p)
        {
            throw new NotImplementedException();
        }

        public Location GetDefinition(Position p)
        {
            throw new NotImplementedException();
        }

        public Location[] GetReferences(Position p, bool includeDeclaration)
        {
            throw new NotImplementedException();
        }

        public CompletionItem[] GetCompletion(Position p)
        {
            throw new NotImplementedException();
        }

        public DocumentSymbol[] GetDocumentSymbols()
        {
            throw new NotImplementedException();
        }

        public WorkspaceEdit Rename(Position p, string newName)
        {
            throw new NotImplementedException();
        }

        public CodeAction[] GetCodeActions(Range r, Diagnostic[] diags)
        {
            throw new NotImplementedException();
        }
    }
}