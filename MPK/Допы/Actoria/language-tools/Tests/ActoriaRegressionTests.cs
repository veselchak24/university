using System.Linq;
using NUnit.Framework;
using SimpleParser;
using SimpleScanner;
using LanguageService;

namespace Tests
{
    [TestFixture]
    public class ActoriaRegressionTests
    {
        private static LanguageService.LanguageService Build(string source)
        {
            var scanner = new Scanner();
            scanner.SetSource(source, 0);
            var parser = new Parser(scanner);
            Assert.IsTrue(parser.Parse());
            return new LanguageService.LanguageService(parser.root, new SourceText(source));
        }
        private static Position At(string source, string word, int last = 0)
        {
            int offset = -1;
            for (int i = 0; i <= last; i++) offset = source.IndexOf(word, offset + 1);
            return new SourceText(source).PositionOf(offset);
        }
        [Test]
        public void ActorAndPatternParametersAreDeclared()
        {
            string source = "actor Printer { receive { case print(msg) => send(self(), msg) } }";
            var svc = Build(source);
            Assert.IsFalse(svc.GetDiagnostics().Any(d => d.Code == "undefined-variable"));
            Assert.IsNotNull(svc.GetDefinition(At(source, "msg", 1)));
            Assert.AreEqual(2, svc.GetReferences(At(source, "msg", 1), true).Length);
        }
        [Test]
        public void RenameRejectsLaterDeclarationInSameScope()
        {
            var svc = Build("let a = 1; let b = 2");
            Assert.IsNull(svc.Rename(new Position(0, 4), "b"));
        }
        [Test]
        public void ShadowedVariablesHaveSeparateReferences()
        {
            string source = "let a = 1;\r\n{ let a = 2; send(x, a) }; send(y, a)";
            var svc = Build(source);
            var inner = svc.GetReferences(new SourceText(source).PositionOf(source.IndexOf("x, a") + 3), true);
            var outer = svc.GetReferences(new SourceText(source).PositionOf(source.IndexOf("y, a") + 3), true);
            Assert.AreEqual(2, inner.Length);
            Assert.AreEqual(2, outer.Length);
            Assert.AreEqual(1, inner[0].Range.Start.Line);
            Assert.AreEqual(0, outer[0].Range.Start.Line);
        }
        [Test]
        public void DeclarationIsExcludedWhenRequested()
        {
            var svc = Build("let a = 1");
            Assert.AreEqual(0, svc.GetReferences(new Position(0, 4), false).Length);
            Assert.AreEqual(1, svc.GetReferences(new Position(0, 4), true).Length);
        }
    }
}