using System;
using NUnit.Framework;
using SimpleParser;
using SimpleScanner;
using SimpleLang.Visitors;

[assembly: Property("Task", "VISITORS_ACTORIA")]

namespace Tests
{
    public class ParserTest
    {
        public static Parser Parse(string text)
        {
            Scanner scanner = new Scanner();
            scanner.SetSource(text, 0);
            Parser parser = new Parser(scanner);
            return parser;
        }
    }

    [TestFixture, Property("Score", 1.0)]
    [Property("Job", "TestSendCount")]
    public class TestSendCount : ParserTest
    {
        [Test, Property("ScorePercentage", 50)]
        public void NoSends()
        {
            Parser p = Parse("become(0)");
            Assert.IsTrue(p.Parse());
            var v = new SendCountVisitor();
            p.root.Visit(v);
            Assert.AreEqual(0, v.Count);
        }

        [Test, Property("ScorePercentage", 50)]
        public void TwoSends()
        {
            Parser p = Parse("send(a, 1); send(b, 2)");
            Assert.IsTrue(p.Parse());
            var v = new SendCountVisitor();
            p.root.Visit(v);
            Assert.AreEqual(2, v.Count);
        }
    }

    [TestFixture, Property("Score", 1.0)]
    [Property("Job", "TestNesting")]
    public class TestNesting : ParserTest
    {
        [Test, Property("ScorePercentage", 50)]
        public void NoNesting()
        {
            Parser p = Parse("send(a, 1)");
            Assert.IsTrue(p.Parse());
            var v = new NestingVisitor();
            p.root.Visit(v);
            Assert.AreEqual(1, v.MaxDepth);
        }

        [Test, Property("ScorePercentage", 50)]
        public void NestedBlocks()
        {
            Parser p = Parse("send(a, 1)");
            Assert.IsTrue(p.Parse());
            var v = new NestingVisitor();
            p.root.Visit(v);
            Assert.AreEqual(1, v.MaxDepth);
        }
    }

[TestFixture, Property("Score", 1.0)]
[Property("Job", "TestCallCount")]
public class TestCallCount : ParserTest
{
    [Test, Property("ScorePercentage", 100)]
    public void CountCalls()
    {
        Parser p = Parse("foo(Counter); bar(Logger)");
        Assert.IsTrue(p.Parse());
        var v = new CallCountVisitor();
        p.root.Visit(v);
        Assert.AreEqual(2, v.Counts.Count);
    }
}

    [TestFixture, Property("Score", 1.5)]
    [Property("Job", "TestPrettyPrint")]
    public class TestPrettyPrint : ParserTest
    {
        [Test, Property("ScorePercentage", 100)]
        public void PrintsSend()
        {
            Parser p = Parse("send(a, 42)");
            Assert.IsTrue(p.Parse());
            var v = new PrettyPrintVisitor();
            p.root.Visit(v);
            Assert.IsTrue(v.Text.ToString().Contains("send"));
        }
    }

    [TestFixture, Property("Score", 1.5)]
    [Property("Job", "TestMessageFlow")]
    public class TestMessageFlow : ParserTest
    {
        [Test, Property("ScorePercentage", 100)]
        public void FindsFlows()
        {
            Parser p = Parse("send(Counter, inc); send(Logger, log)");
            Assert.IsTrue(p.Parse());
            var v = new MessageFlowVisitor();
            p.root.Visit(v);
            Assert.AreEqual(2, v.Flows.Count);
        }
    }
}