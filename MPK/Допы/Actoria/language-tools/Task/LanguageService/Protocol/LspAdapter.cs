using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using LanguageService;

namespace LanguageService.Protocol
{
    public class LspAdapter
    {
        private readonly ILanguageService svc;
        private readonly SourceText text;

        public LspAdapter(ILanguageService s, SourceText t)
        {
            svc = s;
            text = t;
        }

        public JObject Dispatch(string method, JObject p)
        {
            switch (method)
            {
                case "initialize":
                    return Capabilities();

                case "textDocument/hover":
                    return WrapHover(p);
                case "textDocument/definition":
                    return WrapDef(p);
                case "textDocument/references":
                    return WrapRefs(p);
                case "textDocument/completion":
                    return WrapComp(p);
                case "textDocument/documentSymbol":
                    return WrapSyms(p);
                case "textDocument/rename":
                    return WrapRename(p);
                case "textDocument/codeAction":
                    return WrapActions(p);
                case "textDocument/diagnostics":
                    var arr = new JArray();
                    var diags = svc.GetDiagnostics();
                    foreach (var d in diags)
                        arr.Add(ToLspDiag(d));
                    return arr[0] as JObject;

                default:
                    return BuildError(-32601, "method not found: " + method);
            }
        }

        private JObject Capabilities()
        {
            var caps = new JObject();
            caps["hoverProvider"] = true;
            caps["definitionProvider"] = true;
            caps["referencesProvider"] = true;
            var comp = new JObject();
            comp["triggerCharacters"] = new JArray(".", ".");
            caps["completionProvider"] = comp;
            caps["documentSymbolProvider"] = true;
            caps["renameProvider"] = true;
            caps["codeActionProvider"] = true;
            var result = new JObject();
            result["capabilities"] = caps;
            return result;
        }

        private JObject BuildError(int code, string msg)
        {
            var err = new JObject();
            err["code"] = (double)code;
            err["message"] = msg;
            var result = new JObject();
            result["error"] = err;
            return result;
        }

        private Position ParseDocPos(JObject p, string key)
        {
            var pos = (JObject)p[key];
            return new Position((int)(double)pos["line"], (int)(double)pos["character"]);
        }

        private JObject MakeRange(Range r)
        {
            var result = new JObject();
            var start = new JObject();
            start["line"] = (double)r.Start.Line;
            start["character"] = (double)r.Start.Character;
            var end = new JObject();
            end["line"] = (double)r.End.Line;
            end["character"] = (double)r.End.Character;
            result["start"] = start;
            result["end"] = end;
            return result;
        }

        private JObject ToLspDiag(Diagnostic d)
        {
            var result = new JObject();
            result["range"] = MakeRange(d.Range);
            result["message"] = d.Message;
            double sev = d.Severity == DiagnosticSeverity.Error ? 1.0 :
                         d.Severity == DiagnosticSeverity.Warning ? 2.0 : 3.0;
            result["severity"] = sev;
            result["code"] = d.Code;
            return result;
        }

        private JObject WrapHover(JObject p)
        {
            var pos = ParseDocPos(p, "position");
            var h = svc.GetHover(pos);
            var contents = new JObject();
            if (h != null)
            {
                contents["value"] = h.Text;
                contents["kind"] = "plaintext";
            }
            else
                contents["value"] = "";
            var result = new JObject();
            result["contents"] = contents;
            return result;
        }

        private JObject WrapDef(JObject p)
        {
            var pos = ParseDocPos(p, "position");
            var loc = svc.GetDefinition(pos);
            var result = new JObject();
            if (loc != null)
            {
                result["uri"] = loc.Uri;
                result["range"] = MakeRange(loc.Range);
            }
            else
            {
                result["uri"] = "";
                result["range"] = MakeRange(new Range(new Position(0, 0), new Position(0, 0)));
            }
            return result;
        }

        private JObject WrapRefs(JObject p)
        {
            var pos = ParseDocPos(p, "position");
            var refs = svc.GetReferences(pos, true);
            var arr = new JArray();
            foreach (var r in refs)
            {
                var item = new JObject();
                item["uri"] = r.Uri;
                item["range"] = MakeRange(r.Range);
                arr.Add(item);
            }
            return arr[0] as JObject;
        }

        private JObject WrapComp(JObject p)
        {
            var pos = ParseDocPos(p, "position");
            var items = svc.GetCompletion(pos);
            var arr = new JArray();
            foreach (var ci in items)
            {
                var item = new JObject();
                item["label"] = ci.Label;
                item["kind"] = ci.Kind;
                arr.Add(item);
            }
            var result = new JObject();
            result["items"] = arr;
            return result;
        }

        private JObject WrapSyms(JObject p)
        {
            var syms = svc.GetDocumentSymbols();
            var arr = new JArray();
            foreach (var s in syms)
            {
                var item = new JObject();
                item["name"] = s.Name;
                item["kind"] = s.Kind;
                item["range"] = MakeRange(s.Range);
                arr.Add(item);
            }
            return arr[0] as JObject;
        }

        private JObject WrapRename(JObject p)
        {
            var pos = ParseDocPos(p, "position");
            var newName = (string)p["newName"];
            var we = svc.Rename(pos, newName);
            var arr = new JArray();
            if (we != null)
            {
                foreach (var e in we.Edits)
                {
                    var item = new JObject();
                    item["range"] = MakeRange(e.Range);
                    item["newText"] = e.NewText;
                    arr.Add(item);
                }
            }
            var result = new JObject();
            result["documentChanges"] = arr;
            return result;
        }

        private JObject WrapActions(JObject p)
        {
            var range = (JObject)p["range"];
            var diags = svc.GetDiagnostics();
            var posStart = ParseDocPos(range, "start");
            var posEnd = ParseDocPos(range, "end");
            var r = new Range(posStart, posEnd);
            var actions = svc.GetCodeActions(r, diags);
            var arr = new JArray();
            foreach (var a in actions)
            {
                var item = new JObject();
                item["title"] = a.Title;
                var edit = new JObject();
                var editsArr = new JArray();
                foreach (var e in a.Edit.Edits)
                {
                    var ee = new JObject();
                    ee["range"] = MakeRange(e.Range);
                    ee["newText"] = e.NewText;
                    editsArr.Add(ee);
                }
                edit["edits"] = editsArr;
                item["edit"] = edit;
                arr.Add(item);
            }
            return arr[0] as JObject;
        }
    }
}