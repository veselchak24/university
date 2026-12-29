using System;
using NUnit.Framework;
using SimpleParser;
using SimpleScanner;
using SimpleLang.Visitors;
using System.IO;

[assembly: Property("Task", "CODE_GENERATOR_ACTORIA")]

namespace Tests
{
    public class TestHelper
    {
        public static Parser Parse(string text)
        {
            Scanner scanner = new Scanner();
            scanner.SetSource(text, 0);
            Parser parser = new Parser(scanner);
            Assert.IsTrue(parser.Parse());
            return parser;
        }

        public static string GenerateNRun(string text)
        {
            var parser = TestHelper.Parse(text);
            var code = new GenCodeVisitor();
            parser.root.Visit(code);
            code.EndProgram();
            string output = "";
            using (MemoryStream ms = new MemoryStream())
            {
                var sw = new StreamWriter(ms);
                try
                {
                    Console.SetOut(sw);
                    code.RunProgram();
                    sw.Flush();
                    ms.Seek(0, SeekOrigin.Begin);
                    var sr = new StreamReader(ms);
                    output = sr.ReadToEnd().Trim();
                }
                finally
                {
                    sw.Dispose();
                }
            }
            return output;
        }
    }

    [TestFixture, Property("Score", 7)]
    [Property("Job", "TestCodeGenerator")]
    public class TestCodeGenerator
    {
        [Test, Property("ScorePercentage", 25)]
        public void TestSendOutput()
        {
            Assert.AreEqual("42", TestHelper.GenerateNRun(@"send(x, 42)"));
        }

        [Test, Property("ScorePercentage", 25)]
        public void TestLetSend()
        {
            Assert.AreEqual("5", TestHelper.GenerateNRun(@"let x = 5; send(y, x)"));
        }

        [Test, Property("ScorePercentage", 25)]
        public void TestExpression()
        {
            Assert.AreEqual("7", TestHelper.GenerateNRun(@"send(x, 3 + 4)"));
        }

        [Test, Property("ScorePercentage", 25)]
        public void TestComplexExpr()
        {
            Assert.AreEqual("13", TestHelper.GenerateNRun(@"send(x, 2 * 5 + 3)"));
        }
    }
}