using System;
using NUnit.Framework;
using GeneratedLexer;

[assembly: Property("Task", "GENERATED_LEXER_ACTORIA")]

namespace Tests
{
    [TestFixture, Property("Score", 7)]
    [Property("Job", "TestLexer")]
    public class TestFoo
    {
        [Test, Property("ScorePercentage", 15)]
        public void TestIdCount()
        {
            LexerAddon lexer = new LexerAddon(@"actor Counter {
                                                  receive {
                                                    case inc => become(counting)
                                                    case get => send(ret, 0)
                                                  }
                                                }");
            lexer.Lex();
            Assert.AreEqual(5, lexer.idCount); // Counter, inc, counting, get, ret
        }

        [Test, Property("ScorePercentage", 15)]
        public void TestIdInfo()
        {
            LexerAddon lexer = new LexerAddon(@"i22d1 i id3
                                                   Md4 inNd5");
            lexer.Lex();
            Assert.AreEqual(5, lexer.idCount);
            Assert.AreEqual(5, lexer.maxIdLength);
            Assert.AreEqual(1, lexer.minIdLength);
            Assert.AreEqual(3.4, lexer.avgIdLength, 0.001);
        }

        [Test, Property("ScorePercentage", 15)]
        public void TestNumbers()
        {
            LexerAddon lexer = new LexerAddon(@"i22d1 5.6 i 32 id3
                                                   Md4 8.9 inNd5 1 42");
            lexer.Lex();

            Assert.AreEqual(75, lexer.sumInt);
            Assert.AreEqual(14.5, lexer.sumDouble, 0.001);
        }

        [Test, Property("ScorePercentage", 12)]
        public void TestString()
        {
            LexerAddon lexer = new LexerAddon(@"3 389 3 ""ssfsf """);
            lexer.Lex();

            Assert.AreEqual(1, lexer.stringCount);
            Assert.AreEqual(395, lexer.sumInt);
        }

        [Test, Property("ScorePercentage", 13)]
        public void TestSingleLineCmt()
        {
            LexerAddon lexer = new LexerAddon(@"i22d1 5.6 % i 32 id3
                                                   Md4 8.9 inNd5 1 42");
            lexer.Lex();

            Assert.AreEqual(3, lexer.idCount);
            Assert.AreEqual(43, lexer.sumInt);
            Assert.AreEqual(14.5, lexer.sumDouble, 0.001);
        }

        [Test, Property("ScorePercentage", 15)]
        public void TestMultiLineCmt()
        {
            LexerAddon lexer = new LexerAddon(@"i22d1 5.6 {- i 32 id3
                                                   Md4 2.3 2 33-} 8.9 inNd5 1 42");
            lexer.Lex();

            Assert.AreEqual(2, lexer.idCount);
            Assert.AreEqual(43, lexer.sumInt);
            Assert.AreEqual(14.5, lexer.sumDouble, 0.001);
        }

        [Test, Property("ScorePercentage", 15)]
        public void TestMultiLineCmtIds()
        {
            LexerAddon lexer = new LexerAddon(@"i22d1 5.6 {- i 32 id3 Md4 tgg ide2 ids 2.3 2 33-} 8.9 inNd5 1 42");
            lexer.Lex();

            Assert.AreEqual(6, lexer.idsInComment.Count);
            Assert.Contains("i", lexer.idsInComment);
            Assert.Contains("id3", lexer.idsInComment);
            Assert.Contains("Md4", lexer.idsInComment);
            Assert.Contains("tgg", lexer.idsInComment);
            Assert.Contains("ide2", lexer.idsInComment);
            Assert.Contains("ids", lexer.idsInComment);
        }
    }
}
