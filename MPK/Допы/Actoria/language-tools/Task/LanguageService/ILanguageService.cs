using System.Collections.Generic;
using LanguageService;

namespace LanguageService
{
    public interface ILanguageService
    {
        Diagnostic[] GetDiagnostics();
        HoverResult GetHover(Position p);
        Location GetDefinition(Position p);
        Location[] GetReferences(Position p, bool includeDeclaration);
        CompletionItem[] GetCompletion(Position p);
        DocumentSymbol[] GetDocumentSymbols();
        WorkspaceEdit Rename(Position p, string newName);
        CodeAction[] GetCodeActions(Range r, Diagnostic[] diags);
    }
}