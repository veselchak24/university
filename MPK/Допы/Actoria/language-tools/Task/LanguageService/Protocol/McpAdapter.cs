using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace LanguageService.Protocol
{
    public class McpAdapter
    {
        private readonly ILanguageService svc;
        public McpAdapter(ILanguageService svc, SourceText text) { this.svc = svc; }

        public JObject Handle(JObject request)
        {
            JObject result;
            try
            {
                var method = (string)request["method"];
                switch (method)
                {
                    case "initialize":
                        result = new JObject { ["result"] = new JObject {
                            ["protocolVersion"] = "2025-03-26", ["capabilities"] = new JObject { ["tools"] = new JObject() },
                            ["serverInfo"] = new JObject { ["name"] = "Actoria", ["version"] = "1.0" } } };
                        break;
                    case "tools/list": result = ListTools(); break;
                    case "tools/call": result = CallTool((JObject)request["params"]); break;
                    default: result = Error(-32601, "Method not found"); break;
                }
            }
            catch (Exception e) when (e is ArgumentException || e is NullReferenceException || e is InvalidCastException)
            {
                result = Error(-32602, "Invalid parameters");
            }
            result["jsonrpc"] = "2.0";
            if (request["id"] != null) result["id"] = request["id"].DeepClone();
            return result;
        }
        private static JObject Error(int code, string message) =>
            new JObject { ["error"] = new JObject { ["code"] = code, ["message"] = message } };

        private static JObject ListTools()
        {
            var tools = new JArray();
            foreach (string name in new[] { "get_diagnostics", "hover", "definition", "references", "rename_symbol" })
            {
                var properties = new JObject();
                if (name != "get_diagnostics") properties["position"] = new JObject { ["type"] = "object",
                    ["properties"] = new JObject { ["line"] = new JObject { ["type"] = "integer" },
                        ["character"] = new JObject { ["type"] = "integer" } },
                    ["required"] = new JArray("line", "character") };
                if (name == "rename_symbol") properties["newName"] = new JObject { ["type"] = "string" };
                var required = new JArray();
                if (name != "get_diagnostics") required.Add("position");
                if (name == "rename_symbol") required.Add("newName");
                tools.Add(new JObject { ["name"] = name, ["description"] = name.Replace('_', ' '),
                    ["inputSchema"] = new JObject { ["type"] = "object", ["properties"] = properties, ["required"] = required } });
            }
            return new JObject { ["result"] = new JObject { ["tools"] = tools } };
        }
        private static Position Pos(JToken p) => new Position((int)p["line"], (int)p["character"]);
        private JObject CallTool(JObject p)
        {
            string name = (string)p["name"];
            var args = (JObject)p["arguments"] ?? new JObject();
            object value;
            switch (name)
            {
                case "get_diagnostics": value = svc.GetDiagnostics(); break;
                case "hover": value = svc.GetHover(Pos(args["position"])); break;
                case "definition": value = svc.GetDefinition(Pos(args["position"])); break;
                case "references": value = svc.GetReferences(Pos(args["position"]), true); break;
                case "rename_symbol": value = svc.Rename(Pos(args["position"]), (string)args["newName"]); break;
                default: return Error(-32602, "Unknown tool");
            }
            return new JObject { ["result"] = new JObject { ["content"] = new JArray(
                new JObject { ["type"] = "text", ["text"] = JsonConvert.SerializeObject(value) }) } };
        }
    }
}