using System;
using System.IO;
using NUnit.Framework;
using SimpleParser;
using SimpleLexer;

[assembly: Property("Task", "DESCENT_PARSER_ACTORIA")]

namespace Tests
{
    [TestFixture, Property("Score", 7)]
    [Property("Job", "ParserTests")]
    public class TestParser
    {
        private bool Parse(string text)
        {
            TextReader inputReader = new StringReader(text);
            Lexer l = new Lexer(inputReader);
            Parser p = new Parser(l);
            p.Progr();
            return l.LexKind == Tok.EOF;
        }

        [Test, Property("ScorePercentage", 20)]
        public void TestActorDefinition()
        {
            Assert.IsTrue(Parse(@"actor Counter {
  receive {
    case inc => become(counting)
    case get(sender) => send(sender, 0)
  }
}"));
            Assert.IsTrue(Parse(@"actor Printer {
  receive {
    case print(msg) => send(self(), msg)
  }
}"));
        }

        [Test, Property("ScorePercentage", 15)]
        public void TestModule()
        {
            Assert.IsTrue(Parse(@"module Counter {
  export Counter
  actor Counter {
    receive {
      case inc => become(counting)
    }
  }
}"));
        }

        [Test, Property("ScorePercentage", 15)]
        public void TestSupervise()
        {
            Assert.IsTrue(Parse(@"supervise Root {
  strategy one_for_one
  child Counter { restart permanent }
}"));
        }

        [Test, Property("ScorePercentage", 20)]
        public void TestExpressions()
        {
            Assert.IsTrue(Parse(@"actor Calc {
  receive {
    case compute(x, s) => send(s, x + 1)
    case compute(x, s) => send(s, x * 2 - 3)
    case test(a, b) => if a > b then send(self(), a) else send(self(), b)
  }
}"));
        }

        [Test, Property("ScorePercentage", 20)]
        public void TestFullProgram()
        {
            Assert.IsTrue(Parse(@"actor Counter {
  receive {
    case inc => become(counting)
    case get(sender) => send(sender, 0)
  }
}"));
        }

        [Test, Property("ScorePercentage", 10)]
        public void TestSyntaxError()
        {
            Assert.Throws<ParserException>(() => Parse(@"actor Bad {"));
            Assert.Throws<ParserException>(() => Parse(@"actor { }"));
        }
    }
}