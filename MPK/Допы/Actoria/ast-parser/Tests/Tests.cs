using System;
using NUnit.Framework;
using SimpleParser;
using SimpleScanner;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ProgramTree;

[assembly: Property("Task", "AST_PARSER_ACTORIA")]

namespace Tests
{
    [TestFixture, Property("Score", 8)]
    [Property("Job", "TestASTParser")]
    public class TestASTParser
    {
        public static JObject Parse(string text)
        {
            Scanner scanner = new Scanner();
            scanner.SetSource(text, 0);
            Parser parser = new Parser(scanner);
            var b = parser.Parse();
            if (!b)
                Assert.Fail("Parsing failed");
            else
            {
                JsonSerializerSettings jsonSettings = new JsonSerializerSettings();
                jsonSettings.Formatting = Newtonsoft.Json.Formatting.Indented;
                jsonSettings.TypeNameHandling = TypeNameHandling.All;
                string output = JsonConvert.SerializeObject(parser.root, jsonSettings);
                return JObject.Parse(output);
            }
            return null;
        }

        [Test, Property("ScorePercentage", 20)]
        public void TestSendStatement()
        {
            var tree = Parse("send(Counter, inc)");
            Assert.AreEqual("ProgramTree.SendNode, SimpleLang", (string)tree["StList"]["$values"][0]["$type"]);
        }

        [Test, Property("ScorePercentage", 20)]
        public void TestLetStatement()
        {
            var tree = Parse("let x = 42");
            Assert.AreEqual("ProgramTree.LetNode, SimpleLang", (string)tree["StList"]["$values"][0]["$type"]);
            Assert.AreEqual("x", (string)tree["StList"]["$values"][0]["Name"]);
        }

        [Test, Property("ScorePercentage", 20)]
        public void TestSpawnStatement()
        {
            var tree = Parse("spawn(Counter)");
            Assert.AreEqual("ProgramTree.SpawnNode, SimpleLang", (string)tree["StList"]["$values"][0]["$type"]);
        }

        [Test, Property("ScorePercentage", 20)]
        public void TestBecomeStatement()
        {
            var tree = Parse("become(counting)");
            Assert.AreEqual("ProgramTree.BecomeNode, SimpleLang", (string)tree["StList"]["$values"][0]["$type"]);
        }

        [Test, Property("ScorePercentage", 20)]
        public void TestExpression()
        {
            var tree = Parse("x + y * 2");
            Assert.AreEqual("ProgramTree.ExprStatementNode, SimpleLang", (string)tree["StList"]["$values"][0]["$type"]);
            var exprNode = tree["StList"]["$values"][0]["Expr"];
            Assert.AreEqual("ProgramTree.BinOpNode, SimpleLang", (string)exprNode["$type"]);
        }
    }
}