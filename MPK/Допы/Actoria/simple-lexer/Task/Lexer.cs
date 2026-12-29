using System;
using System.Collections.Generic;
using System.IO;

namespace SimpleLexer
{
    public class LexerException : Exception
    {
        public LexerException(string msg) : base(msg) { }
    }

    public enum Tok
    {
        EOF, ID, INUM, ACTOR, RECEIVE, CASE, SEND, SPAWN, SELF, BECOME, STOP,
        ARROW, LPAREN, RPAREN, LBRACE, RBRACE, COMMA, SEMICOLON
    }

    public class Lexer
    {
        private readonly string source;
        private int index, row = 1, col = 1;
        private readonly Dictionary<string, Tok> keywordsMap = new Dictionary<string, Tok>
        {
            ["actor"] = Tok.ACTOR, ["receive"] = Tok.RECEIVE, ["case"] = Tok.CASE,
            ["send"] = Tok.SEND, ["spawn"] = Tok.SPAWN, ["self"] = Tok.SELF,
            ["become"] = Tok.BECOME, ["stop"] = Tok.STOP
        };

        public int LexRow, LexCol;
        public Tok LexKind;
        public string LexText = "";
        public int LexValue;

        public Lexer(TextReader input)
        {
            source = input.ReadToEnd();
            NextLexem();
        }

        private char Current => index < source.Length ? source[index] : '\0';
        private char Peek => index + 1 < source.Length ? source[index + 1] : '\0';

        private void NextCh()
        {
            if (index >= source.Length) return;
            if (source[index++] == '\n') { row++; col = 1; }
            else col++;
        }

        public string FinishCurrentLine()
        {
            int start = index;
            while (start > 0 && source[start - 1] != '\n') start--;
            int end = source.IndexOf('\n', start);
            return source.Substring(start, (end < 0 ? source.Length : end) - start).TrimEnd('\r');
        }

        private void SkipTrivia()
        {
            while (true)
            {
                while (char.IsWhiteSpace(Current)) NextCh();
                if (Current == '%' || (Current == '-' && Peek == '-'))
                {
                    while (Current != '\0' && Current != '\n') NextCh();
                }
                else if (Current == '{' && Peek == '-')
                {
                    int startRow = row, startCol = col, depth = 1;
                    NextCh(); NextCh();
                    while (depth > 0)
                    {
                        if (Current == '\0') throw new LexerException($"Незакрытый комментарий ({startRow}:{startCol})");
                        if (Current == '{' && Peek == '-') { depth++; NextCh(); NextCh(); }
                        else if (Current == '-' && Peek == '}') { depth--; NextCh(); NextCh(); }
                        else NextCh();
                    }
                }
                else return;
            }
        }

        public void NextLexem()
        {
            SkipTrivia();
            LexRow = row; LexCol = col;
            int start = index;
            if (Current == '\0') LexKind = Tok.EOF;
            else if (char.IsLetter(Current) || Current == '_')
            {
                do NextCh(); while (char.IsLetterOrDigit(Current) || Current == '_');
                string word = source.Substring(start, index - start);
                LexKind = keywordsMap.TryGetValue(word, out var kind) ? kind : Tok.ID;
            }
            else if (char.IsDigit(Current))
            {
                do NextCh(); while (char.IsDigit(Current));
                if (!int.TryParse(source.Substring(start, index - start), out LexValue))
                    throw new LexerException($"Число вне диапазона int ({LexRow}:{LexCol})");
                LexKind = Tok.INUM;
            }
            else
            {
                char ch = Current;
                NextCh();
                switch (ch)
                {
                    case '{': LexKind = Tok.LBRACE; break;
                    case '}': LexKind = Tok.RBRACE; break;
                    case '(': LexKind = Tok.LPAREN; break;
                    case ')': LexKind = Tok.RPAREN; break;
                    case ',': LexKind = Tok.COMMA; break;
                    case ';': LexKind = Tok.SEMICOLON; break;
                    case '=' when Current == '>': NextCh(); LexKind = Tok.ARROW; break;
                    default: throw new LexerException($"Недопустимый символ '{ch}' ({LexRow}:{LexCol})");
                }
            }
            LexText = source.Substring(start, index - start);
        }

        public string TokToString(Tok t) => t == Tok.ID ? t + " " + LexText :
            t == Tok.INUM ? t + " " + LexValue : t.ToString();
    }
}