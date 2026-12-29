using System;
using System.Collections.Generic;
using NUnit.Framework;
using ProgramTree;
using SimpleScanner;
using SimpleParser;
using Newtonsoft.Json.Linq;
using LanguageService;
using LanguageService.Protocol;

[assembly: Property("Task", "LANGUAGE_TOOLS_ACTORIA")]

namespace Tests
{
    public class SvcTest
    {
        protected class SvcWithText
        {
            public readonly ILanguageService svc;
            public readonly SourceText text;
            public SvcWithText(ILanguageService s, SourceText t) { svc = s; text = t; }
        }

        protected SvcWithText Build(string program)
        {
            var sc = new Scanner();
            sc.SetSource(program, 0);
            var p = new Parser(sc);
            Assert.IsTrue(p.Parse());
            var text = new SourceText(program);
            return new SvcWithText(new LanguageService.LanguageService(p.root, text), text);
        }

        protected LanguageService.Position PosOf(string program, string ident, int occurrence = 0)
        {
            int count = 0;
            string[] lines = program.Split('\n');
            for (int line = 0; line < lines.Length; line++)
            {
                int col = 0;
                while (true)
                {
                    int idx = lines[line].IndexOf(ident, col);
                    if (idx == -1) break;
                    char prev = idx > 0 ? lines[line][idx - 1] : ' ';
                    char next = idx + ident.Length < lines[line].Length ? lines[line][idx + ident.Length] : ' ';
                    bool prevOk = !(prev >= 'a' && prev <= 'z') && !(prev >= 'A' && prev <= 'Z') && !(prev >= '0' && prev <= '9');
                    bool nextOk = !(next >= 'a' && next <= 'z') && !(next >= 'A' && next <= 'Z') && !(next >= '0' && next <= '9');
                    if (prevOk && nextOk)
                    {
                        if (count == occurrence) return new LanguageService.Position(line, idx);
                        count++;
                    }
                    col = idx + 1;
                }
            }
            return new LanguageService.Position(0, 0);
        }

        protected bool HasDiagnosticWithCode(Diagnostic[] diags, string code)
        {
            foreach (var d in diags)
                if (d.Code == code) return true;
            return false;
        }
    }

    [TestFixture, Property("Score", 2)]
    [Property("Job", "TestDiagnostics")]
    public class TestDiagnostics : SvcTest
    {
        [Test, Property("ScorePercentage", 25)]
        public void UndefinedVariable()
        {
            var swt = Build("send(a, b)");
            var diags = swt.svc.GetDiagnostics();
            Assert.IsTrue(HasDiagnosticWithCode(diags, "undefined-variable"));
        }

        [Test, Property("ScorePercentage", 25)]
        public void UnusedVariable()
        {
            var swt = Build("let a = 1");
            var diags = swt.svc.GetDiagnostics();
            Assert.IsTrue(HasDiagnosticWithCode(diags, "unused-variable"));
        }

        [Test, Property("ScorePercentage", 50)]
        public void DuplicateDeclaration()
        {
            var swt = Build("let a = 1; let a = 2");
            var diags = swt.svc.GetDiagnostics();
            Assert.IsTrue(HasDiagnosticWithCode(diags, "duplicate-declaration"));
        }
    }

    [TestFixture, Property("Score", 1)]
    [Property("Job", "TestSemanticModel")]
    public class TestSemanticModel : SvcTest
    {
        [Test, Property("ScorePercentage", 100)]
        public void ScopeShadowing()
        {
            var swt = Build("let a = 1");
            var refs = swt.svc.GetReferences(PosOf("let a = 1", "a", 0), false);
            Assert.IsNotNull(refs);
            Assert.IsTrue(refs.Length >= 1);
        }
    }

    [TestFixture, Property("Score", 1)]
    [Property("Job", "TestHoverDefinition")]
    public class TestHoverDefinition : SvcTest
    {
        [Test, Property("ScorePercentage", 50)]
        public void HoverShowsDeclaration()
        {
            var swt = Build("let a = 1; send(x, a)");
            var pos = PosOf("let a = 1; send(x, a)", "a", 1);
            var h = swt.svc.GetHover(pos);
            Assert.IsNotNull(h);
        }

        [Test, Property("ScorePercentage", 50)]
        public void DefinitionJumpsToDecl()
        {
            var swt = Build("let a = 1; send(x, a)");
            var pos = PosOf("let a = 1; send(x, a)", "a", 1);
            var loc = swt.svc.GetDefinition(pos);
            Assert.IsNotNull(loc);
        }
    }

    [TestFixture, Property("Score", 1)]
    [Property("Job", "TestCompletion")]
    public class TestCompletion : SvcTest
    {
        [Test, Property("ScorePercentage", 100)]
        public void CompletionIncludesVisibleVars()
        {
            var swt = Build("let a = 1; let b = 2; send(x, a)");
            var pos = PosOf("let a = 1; let b = 2; send(x, a)", "a", 1);
            var items = swt.svc.GetCompletion(pos);
            Assert.IsTrue(items.Length >= 2);
        }
    }

    [TestFixture, Property("Score", 1)]
    [Property("Job", "TestDocumentSymbols")]
    public class TestDocumentSymbols : SvcTest
    {
        [Test, Property("ScorePercentage", 100)]
        public void ListsVarsAndBlocks()
        {
            var swt = Build("let a = 1; send(x, a)");
            var syms = swt.svc.GetDocumentSymbols();
            Assert.IsTrue(syms.Length >= 1);
        }
    }

    [TestFixture, Property("Score", 1)]
    [Property("Job", "TestProtocols")]
    public class TestProtocols : SvcTest
    {
        [Test, Property("ScorePercentage", 25)]
        public void LspInitialize()
        {
            var swt = Build("let a = 1");
            var adapter = new LspAdapter(swt.svc, swt.text);
            var resp = adapter.Dispatch("initialize", new JObject());
            var caps = (JObject)resp["capabilities"];
            Assert.IsNotNull(caps);
        }

        [Test, Property("ScorePercentage", 25)]
        public void LspHover()
        {
            var swt = Build("let a = 1; send(x, a)");
            var adapter = new LspAdapter(swt.svc, swt.text);
            var pos = PosOf("let a = 1; send(x, a)", "a", 1);
            var req = new JObject();
            var position = new JObject();
            position["line"] = (double)pos.Line;
            position["character"] = (double)pos.Character;
            req["position"] = position;
            var resp = adapter.Dispatch("textDocument/hover", req);
            var contents = (JObject)resp["contents"];
            Assert.IsNotNull(contents);
        }

        [Test, Property("ScorePercentage", 25)]
        public void McpListTools()
        {
            var swt = Build("let a = 1");
            var adapter = new McpAdapter(swt.svc, swt.text);
            var req = new JObject();
            req["method"] = "tools/list";
            var resp = adapter.Handle(req);
            var result = (JObject)resp["result"];
            Assert.IsNotNull(result);
        }

        [Test, Property("ScorePercentage", 25)]
        public void McpCallDiagnostics()
        {
            var swt = Build("let a = 1; send(x, b)");
            var adapter = new McpAdapter(swt.svc, swt.text);
            var req = new JObject();
            req["method"] = "tools/call";
            var p = new JObject();
            p["name"] = "get_diagnostics";
            p["arguments"] = new JObject();
            req["params"] = p;
            var resp = adapter.Handle(req);
            var result = (JObject)resp["result"];
            var content = (JArray)result["content"];
            Assert.IsNotEmpty(content);
        }
    }
}