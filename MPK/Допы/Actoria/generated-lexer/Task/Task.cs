using System;
using System.Text;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ScannerHelper;
using SimpleScanner;
using System.IO;

namespace GeneratedLexer
{
    public class LexerException : System.Exception
    {
        public LexerException(string msg)
            : base(msg)
        {
        }
    }

    public static class LexerMain
    {
        public static void Lex(string[] args)
        {
            System.Threading.Thread.CurrentThread.CurrentCulture =
                new System.Globalization.CultureInfo("en-US");

            var fname = @"..\..\a.txt";
            Console.WriteLine(File.ReadAllText(fname));
            Console.WriteLine("-------------------------");

            LexerAddon lexer = new LexerAddon(File.ReadAllText(fname));
            lexer.Lex();

            Console.WriteLine("number of id: {0:D}", lexer.idCount);
            Console.WriteLine("average length of the id: {0:N}", lexer.avgIdLength);
            Console.WriteLine("min length of the id: {0:D}", lexer.minIdLength);
            Console.WriteLine("max length of the id: {0:D}", lexer.maxIdLength);

            Console.WriteLine();
            Console.WriteLine("sum of int: {0:D}", lexer.sumInt);
            Console.WriteLine("sum of double: {0:N}", lexer.sumDouble);

            Console.WriteLine();
            Console.WriteLine("identifiers inside block comments:");
            foreach (var id in lexer.idsInComment)
                Console.WriteLine("  {0}", id);
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            LexerMain.Lex(args);
        }
    }
}
