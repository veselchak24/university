using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using SimpleLexer;
using SimpleParser;

namespace ParserDemo
{
    class Program
    {
        public static void Main()
        {
            string fileContents = @"module Counter {
  export Counter

  actor Counter {
    receive {
      case inc => become(counting(1))
      case get(sender) => send(sender, 0)
    }
  }

  fn counting(n: int) = {
    receive {
      case inc => become(counting(n + 1))
      case get(sender) => send(sender, n)
    }
  }
}

supervise Root {
  strategy one_for_one
  child Counter { restart permanent }
}

actor Main {
  receive {
    case start =>
      let c = spawn(Counter)
      send(c, inc)
      send(c, get(self()))
    case reply(n) => write(n)
  }
}";
            TextReader inputReader = new StringReader(fileContents);
            Lexer l = new Lexer(inputReader);
            Parser p = new Parser(l);
            try
            {
                p.Progr();
                Console.WriteLine("Parsing successful!");
                if (l.LexKind == Tok.EOF)
                    Console.WriteLine("All input consumed.");
                else
                    Console.WriteLine("Unexpected tokens remain.");
            }
            catch (ParserException e)
            {
                Console.WriteLine("parser error: " + e.Message);
            }
        }
    }
}