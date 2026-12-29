using System;
using System.IO;
using System.Text;
using SimpleScanner;
using ScannerHelper;
using System.Collections.Generic;

namespace GeneratedLexer
{
    public class LexerAddon
    {
        public Scanner myScanner;

        public int idCount = 0;
        public int minIdLength = Int32.MaxValue;
        public double avgIdLength = 0;
        public int maxIdLength = 0;
        public int sumInt = 0;
        public double sumDouble = 0.0;
        public int stringCount = 0;
        public List<string> idsInComment = new List<string>();

        private string programText;
        private int sumIdLength = 0;

        public LexerAddon(string programText)
        {
            this.programText = programText;
            byte[] bytes = Encoding.UTF8.GetBytes(programText);
            MemoryStream inputStream = new MemoryStream(bytes);
            myScanner = new Scanner(inputStream);
        }

        public void Lex()
        {
            System.Threading.Thread.CurrentThread.CurrentCulture =
                new System.Globalization.CultureInfo("en-US");

            int tok = 0;
            do
            {
                tok = myScanner.yylex();

                // TODO: track idCount, id length stats, sumInt, sumDouble, stringCount, idsInComment

                if (tok == (int)Tok.EOF)
                    break;
            } while (true);
        }
    }
}
