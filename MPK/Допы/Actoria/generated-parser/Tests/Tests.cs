using System;
using NUnit.Framework;
using SimpleParser;
using SimpleScanner;

[assembly: Property("Task", "GENERATED_PARSER_ACTORIA")]

namespace Tests
{
    [TestFixture, Property("Score", 8)]
    [Property("Job", "TestParser")]
    public class TestParser
    {
        private bool Parse(string text)
        {
            Scanner scanner = new Scanner();
            scanner.SetSource(text, 0);
            Parser parser = new Parser(scanner);
            return parser.Parse();
        }

        [Test, Property("ScorePercentage", 20)]
        public void TestActorDefinition()
        {
            Assert.True(Parse(@"actor Counter {
  receive {
    case inc => become(counting)
    case get(sender) => send(sender, 0)
  }
}"));
        }

        [Test, Property("ScorePercentage", 20)]
        public void TestModule()
        {
            Assert.True(Parse(@"module Counter {
  export Counter
  actor Counter {
    receive {
      case inc => become(counting(1))
    }
  }
}"));
        }

        [Test, Property("ScorePercentage", 20)]
        public void TestSupervise()
        {
            Assert.True(Parse(@"supervise Root {
  strategy one_for_one
  child Counter { restart permanent }
}"));
        }

        [Test, Property("ScorePercentage", 20)]
        public void TestExpressions()
        {
            Assert.True(Parse(@"actor Calc {
  receive {
    case compute(x, s) => send(s, x + 1)
    case compute(x, s) => send(s, x * 2 - 3)
  }
}"));
        }

        [Test, Property("ScorePercentage", 20)]
        public void TestFullProgram()
        {
            Assert.True(Parse(@"actor Counter {
  receive {
    case inc => become(counting)
    case get(sender) => send(sender, 0)
  }
}

actor Main {
  receive {
    case start => send(Counter, inc)
  }
}"));
        }
    }
}