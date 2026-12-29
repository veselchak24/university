using System;
using NUnit.Framework;
using System.IO;
using SimpleLexer;
using System.Collections.Generic;
using System.Linq;

[assembly: Property("Task", "SIMPLE_LEXER_ACTORIA")]

namespace TestSimpleLexer
{
    public class LexemList : List<KeyValuePair<Tok, string>>
    {
        public void Add(Tok key, string value)
        {
            var element = new KeyValuePair<Tok, string>(key, value);
            this.Add(element);
        }
    }

    [TestFixture, Property("Score", 0.8)]
    [Property("Job", "FIRST_TASK")]
    public class TestSimpleLexer
    {
        public static List<KeyValuePair<Tok, string>> getLexerOutput(Lexer l)
        {
            List<KeyValuePair<Tok, string>> result = new List<KeyValuePair<Tok, string>>();
            do
            {
                result.Add(new KeyValuePair<Tok, string>(l.LexKind, l.LexText));
                l.NextLexem();
            } while (l.LexKind != Tok.EOF);
            return result;
        }

        [Test, Property("ScorePercentage", 50)]
        public void TestId()
        {
            string text = @"myActor";
            TextReader inputReader = new StringReader(text);
            Lexer l = new Lexer(inputReader);
            var lexems = getLexerOutput(l);
            Assert.IsTrue(lexems.Count == 1);
            Assert.IsTrue(lexems.First().Key == Tok.ID);
            Assert.IsTrue(lexems.First().Value == "myActor");
        }

        [Test, Property("ScorePercentage", 50)]
        public void TestIntNum()
        {
            string text = @"42";
            TextReader inputReader = new StringReader(text);
            Lexer l = new Lexer(inputReader);
            var lexems = getLexerOutput(l);
            Assert.IsTrue(lexems.Count == 1);
            Assert.IsTrue(lexems.First().Key == Tok.INUM);
            Assert.IsTrue(lexems.First().Value == "42");
        }
    }

    [TestFixture, Property("Score", 1.0)]
    [Property("Job", "TestKeywords")]
    public class TestKeywords
    {
        [Test, Property("ScorePercentage", 50)]
        public void TestAllKeywords()
        {
            string text = @"actor receive case send spawn self become stop";
            TextReader inputReader = new StringReader(text);
            Lexer l = new Lexer(inputReader);
            var lexems = TestSimpleLexer.getLexerOutput(l);
            Assert.IsTrue(lexems.Count == 8);
            CollectionAssert.AreEqual(new LexemList()
            {
                {Tok.ACTOR, "actor"},
                {Tok.RECEIVE, "receive"},
                {Tok.CASE, "case"},
                {Tok.SEND, "send"},
                {Tok.SPAWN, "spawn"},
                {Tok.SELF, "self"},
                {Tok.BECOME, "become"},
                {Tok.STOP, "stop"},
            }.ToList(), lexems);
        }

        [Test, Property("ScorePercentage", 50)]
        public void TestKeywordVsId()
        {
            string text = @"actor receiveCase caseSensitive";
            TextReader inputReader = new StringReader(text);
            Lexer l = new Lexer(inputReader);
            var lexems = TestSimpleLexer.getLexerOutput(l);
            Assert.IsTrue(lexems.Count == 3);
            Assert.AreEqual(Tok.ACTOR, lexems[0].Key);
            Assert.AreEqual(Tok.ID, lexems[1].Key);
            Assert.AreEqual(Tok.ID, lexems[2].Key);
        }
    }

    [TestFixture, Property("Score", 0.8)]
    [Property("Job", "TestPunctuation")]
    public class TestPunctuation
    {
        [Test, Property("ScorePercentage", 50)]
        public void TestBasicPunctuation()
        {
            string text = @"{ } ( ) , ; =>";
            TextReader inputReader = new StringReader(text);
            Lexer l = new Lexer(inputReader);
            var lexems = TestSimpleLexer.getLexerOutput(l);
            Assert.IsTrue(lexems.Count == 7);
            CollectionAssert.AreEqual(new LexemList()
            {
                {Tok.LBRACE, "{"},
                {Tok.RBRACE, "}"},
                {Tok.LPAREN, "("},
                {Tok.RPAREN, ")"},
                {Tok.COMMA, ","},
                {Tok.SEMICOLON, ";"},
                {Tok.ARROW, "=>"}
            }.ToList(), lexems);
        }

        [Test, Property("ScorePercentage", 50)]
        public void TestArrowVsPrefix()
        {
            string text = @"main => receiver => stop";
            TextReader inputReader = new StringReader(text);
            Lexer l = new Lexer(inputReader);
            var lexems = TestSimpleLexer.getLexerOutput(l);
            Assert.IsTrue(lexems.Count == 5);
            // '=' alone must not be tokenized - only '=>'
            Assert.AreEqual(Tok.ID, lexems[0].Key);
            Assert.AreEqual(Tok.ID, lexems[2].Key);
        }
    }

    [TestFixture, Property("Score", 1.0)]
    [Property("Job", "TestComments")]
    public class TestComments
    {
        [Test, Property("ScorePercentage", 33)]
        public void TestLineComment()
        {
            string text = @"actor Main % this is a comment
                            receive { }";
            TextReader inputReader = new StringReader(text);
            Lexer l = new Lexer(inputReader);
            var lexems = TestSimpleLexer.getLexerOutput(l);
            // ACTOR, ID(Main), RECEIVE, LBRACE, RBRACE
            Assert.IsTrue(lexems.Count == 5);
        }

        [Test, Property("ScorePercentage", 33)]
        public void TestLineCommentEOF()
        {
            string text = @"actor Main % comment at end";
            TextReader inputReader = new StringReader(text);
            Lexer l = new Lexer(inputReader);
            var lexems = TestSimpleLexer.getLexerOutput(l);
            Assert.IsTrue(lexems.Count == 2); // ACTOR, ID
        }

        [Test, Property("ScorePercentage", 34)]
        public void TestLineCommentBetweenTokens()
        {
            string text = @"actor
                            % ignore this
                            Main";
            TextReader inputReader = new StringReader(text);
            Lexer l = new Lexer(inputReader);
            var lexems = TestSimpleLexer.getLexerOutput(l);
            Assert.IsTrue(lexems.Count == 2); // ACTOR, ID
        }
    }

    [TestFixture, Property("Score", 1.2)]
    [Property("Job", "TestFullProgram")]
    public class TestFullProgram
    {
        [Test, Property("ScorePercentage", 100)]
        public void TestCounterActor()
        {
            string text = @"actor Counter {
  receive {
    case inc => become(counting)
    case get(sender) => send(sender, 0)
  }
}";
            TextReader inputReader = new StringReader(text);
            Lexer l = new Lexer(inputReader);
            var lexems = TestSimpleLexer.getLexerOutput(l);
            Assert.IsTrue(lexems.Count > 20);
            Assert.AreEqual(Tok.ACTOR, lexems[0].Key);
            Assert.AreEqual(Tok.ID, lexems[1].Key); // Counter
            Assert.AreEqual(Tok.LBRACE, lexems[2].Key);
        }
    }

    [TestFixture, Property("Score", 1.2)]
    [Property("Job", "TestLexerErrors")]
    public class TestLexerErrors
    {
        [Test, Property("ScorePercentage", 50)]
        public void TestBadChar()
        {
            string text = @"actor @";
            TextReader inputReader = new StringReader(text);
            Lexer l = new Lexer(inputReader);
            Assert.Throws<LexerException>(() => TestSimpleLexer.getLexerOutput(l));
        }

        [Test, Property("ScorePercentage", 50)]
        public void TestLoneEqual()
        {
            string text = @"actor = Main";
            TextReader inputReader = new StringReader(text);
            Lexer l = new Lexer(inputReader);
            Assert.Throws<LexerException>(() => TestSimpleLexer.getLexerOutput(l));
        }
    }
}