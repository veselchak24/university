using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using LanguageService;

namespace LanguageService.Protocol
{
    public class McpAdapter
    {
        private readonly ILanguageService svc;
        private readonly SourceText text;

        public McpAdapter(ILanguageService s, SourceText t)
        {
            svc = s;
            text = t;
        }

        public JObject Handle(JObject request)
        {
            var method = (string)request["method"];
            if (method == "initialize") return Handshake();
            if (method == "tools/list") return ListTools();
            if (method == "tools/call") return CallTool((JObject)request["params"]);
            return BuildError(-32601, "method not found");
        }

        private JObject Handshake()
        {
            var caps = new JObject();
            caps["tools"] = new JObject();
            var result = new JObject();
            result["protocolVersion"] = "2025-03-26";
            result["capabilities"] = caps;
            var outer = new JObject();
            outer["jsonrpc"] = "2.0";
            outer["result"] = result;
            return outer;
        }

        private JObject ListTools()
        {
            var tools = new JArray();
            var t1 = new JObject(); t1["name"] = "get_diagnostics"; t1["description"] = "Get all diagnostics for the program"; tools.Add(t1);
            var t2 = new JObject(); t2["name"] = "hover"; t2["description"] = "Get hover information at a position"; tools.Add(t2);
            var t3 = new JObject(); t3["name"] = "definition"; t3["description"] = "Go to definition at a position"; tools.Add(t3);
            var t4 = new JObject(); t4["name"] = "references"; t4["description"] = "Get all references at a position"; tools.Add(t4);
            var t5 = new JObject(); t5["name"] = "rename_symbol"; t5["description"] = "Rename a symbol at a position"; tools.Add(t5);
            var result = new JObject();
            result["tools"] = tools;
            var outer = new JObject();
            outer["result"] = result;
            return outer;
        }

        private JObject CallTool(JObject p)
        {
            var name = (string)p["name"];
            var args = (JObject)(p["arguments"] ?? new JObject());
            switch (name)
            {
                case "get_diagnostics":
                    return MakeContent(svc.GetDiagnostics());
                case "hover":
                    return MakeContent(svc.GetHover(ParseMcpPos(args, "position")));
                case "definition":
                    return MakeContent(svc.GetDefinition(ParseMcpPos(args, "position")));
                case "references":
                    return MakeContent(svc.GetReferences(ParseMcpPos(args, "position"), true));
                case "rename_symbol":
                    return MakeContent(svc.Rename(ParseMcpPos(args, "position"), (string)args["newName"]));
                default:
                    return BuildError(-32602, "unknown tool");
            }
        }

        private Position ParseMcpPos(JObject args, string key)
        {
            var pos = (JObject)args[key];
            return new Position((int)(double)pos["line"], (int)(double)pos["character"]);
        }

        private JObject MakeContent(object result)
        {
            var textItem = new JObject();
            textItem["type"] = "text";
            string jsonText;
            if (result is Diagnostic[])
            {
                var arr = new JArray();
                var diags = result as Diagnostic[];
                foreach (var d in diags)
                {
                    var jo = new JObject();
                    jo["code"] = d.Code;
                    jo["message"] = d.Message;
                    arr.Add(jo);
                }
                jsonText = arr.ToString();
            }
            else
                jsonText = result.ToString();
            textItem["text"] = jsonText;
            var content = new JArray();
            content.Add(textItem);
            var resultObj = new JObject();
            resultObj["content"] = content;
            var outer = new JObject();
            outer["result"] = resultObj;
            return outer;
        }

        private JObject BuildError(int code, string msg)
        {
            var err = new JObject();
            err["code"] = (double)code;
            err["message"] = msg;
            var outer = new JObject();
            outer["error"] = err;
            return outer;
        }
    }
}