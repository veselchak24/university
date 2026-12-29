using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SimpleScanner;
using ScannerHelper;

namespace GeneratedLexer
{
    public class LexerAddon
    {
        public readonly Scanner myScanner;
        public int idCount, minIdLength, maxIdLength, sumInt, stringCount;
        public double avgIdLength, sumDouble;
        public readonly List<string> idsInComment = new List<string>();
        private static readonly HashSet<string> Keywords = new HashSet<string>(
            "actor receive case send spawn self become stop type match module import export supervise strategy child restart try catch fn let if else and or not then".Split(' '));
        private int totalIdLength;

        public LexerAddon(string programText)
        {
            myScanner = new Scanner(new MemoryStream(Encoding.UTF8.GetBytes(programText)));
        }

        public void Lex()
        {
            minIdLength = int.MaxValue;
            int tok;
            while ((tok = myScanner.yylex()) != (int)Tok.EOF)
            {
                switch ((Tok)tok)
                {
                    case Tok.ID:
                        int length = myScanner.yytext.Length;
                        idCount++; totalIdLength += length;
                        minIdLength = System.Math.Min(minIdLength, length);
                        maxIdLength = System.Math.Max(maxIdLength, length);
                        break;
                    case Tok.INUM: sumInt += myScanner.LexValueInt; break;
                    case Tok.RNUM: sumDouble += myScanner.LexValueDouble; break;
                    case Tok.STRING: stringCount++; break;
                }
            }
            avgIdLength = idCount == 0 ? 0 : (double)totalIdLength / idCount;
            if (idCount == 0) minIdLength = 0;
            idsInComment.AddRange(myScanner.CommentIds.Where(id => !Keywords.Contains(id)));
        }
    }
}