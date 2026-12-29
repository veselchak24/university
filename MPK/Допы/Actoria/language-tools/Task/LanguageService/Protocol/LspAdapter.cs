using System;
using Newtonsoft.Json.Linq;

namespace LanguageService.Protocol
{
    public class LspAdapter
    {
        private readonly ILanguageService svc;
        private const string Uri = "file:///document";
        public LspAdapter(ILanguageService svc, SourceText text) { this.svc = svc; }
        private static Position Pos(JToken p) => new Position((int)p["line"], (int)p["character"]);
        private static JObject RangeJson(Range r) => JObject.FromObject(new
        {
            start = new { line = r.Start.Line, character = r.Start.Character },
            end = new { line = r.End.Line, character = r.End.Character }
        });
        private static JObject LocationJson(Location l) => new JObject { ["uri"] = l.Uri, ["range"] = RangeJson(l.Range) };
        private static JArray Edits(WorkspaceEdit e)
        {
            var a = new JArray();
            if (e != null) foreach (var edit in e.Edits)
                a.Add(new JObject { ["range"] = RangeJson(edit.Range), ["newText"] = edit.NewText });
            return a;
        }
        public JToken Dispatch(string method, JObject p)
        {
            switch (method)
            {
                case "initialize":
                    return new JObject { ["capabilities"] = new JObject {
                        ["hoverProvider"] = true, ["definitionProvider"] = true, ["referencesProvider"] = true,
                        ["completionProvider"] = new JObject(), ["documentSymbolProvider"] = true,
                        ["renameProvider"] = true, ["codeActionProvider"] = true } };
                case "textDocument/hover":
                    var h = svc.GetHover(Pos(p["position"]));
                    return h == null ? JValue.CreateNull() : new JObject {
                        ["contents"] = new JObject { ["kind"] = "plaintext", ["value"] = h.Text },
                        ["range"] = RangeJson(h.Range) };
                case "textDocument/definition":
                    var d = svc.GetDefinition(Pos(p["position"]));
                    return d == null ? JValue.CreateNull() : LocationJson(d);
                case "textDocument/references":
                    var refs = new JArray();
                    foreach (var loc in svc.GetReferences(Pos(p["position"]), (bool?)p["context"]?["includeDeclaration"] ?? false))
                        refs.Add(LocationJson(loc));
                    return refs;
                case "textDocument/completion":
                    var items = new JArray();
                    foreach (var item in svc.GetCompletion(Pos(p["position"])))
                        items.Add(new JObject { ["label"] = item.Label, ["kind"] = 6 });
                    return new JObject { ["isIncomplete"] = false, ["items"] = items };
                case "textDocument/documentSymbol":
                    var symbols = new JArray();
                    foreach (var s in svc.GetDocumentSymbols())
                        symbols.Add(new JObject { ["name"] = s.Name, ["kind"] = 13,
                            ["range"] = RangeJson(s.Range), ["selectionRange"] = RangeJson(s.Range) });
                    return symbols;
                case "textDocument/rename":
                    var edit = svc.Rename(Pos(p["position"]), (string)p["newName"]);
                    return edit == null ? JValue.CreateNull() : new JObject { ["changes"] = new JObject { [Uri] = Edits(edit) } };
                case "textDocument/codeAction":
                    var range = p["range"];
                    var actions = new JArray();
                    foreach (var action in svc.GetCodeActions(new Range(Pos(range["start"]), Pos(range["end"])), svc.GetDiagnostics()))
                        actions.Add(new JObject { ["title"] = action.Title, ["kind"] = "quickfix",
                            ["edit"] = new JObject { ["changes"] = new JObject { [Uri] = Edits(action.Edit) } } });
                    return actions;
                case "textDocument/diagnostics":
                    var diagnostics = new JArray();
                    foreach (var diag in svc.GetDiagnostics())
                        diagnostics.Add(new JObject { ["range"] = RangeJson(diag.Range), ["code"] = diag.Code,
                            ["message"] = diag.Message, ["severity"] = (int)diag.Severity + 1 });
                    return new JObject { ["kind"] = "full", ["items"] = diagnostics };
                default:
                    return new JObject { ["error"] = new JObject { ["code"] = -32601, ["message"] = "Method not found" } };
            }
        }
    }
}