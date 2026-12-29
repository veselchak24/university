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
        EOF, ID, INUM,
        ACTOR, RECEIVE, CASE, SEND, SPAWN, SELF, BECOME, STOP,
        ARROW, LPAREN, RPAREN, LBRACE, RBRACE, COMMA, SEMICOLON,
    }

    public class Lexer
    {
        private char currentCh;
        public int LexRow, LexCol;
        private int row, col;
        private TextReader inputReader;
        private Dictionary<string, Tok> keywordsMap;
        public Tok LexKind;
        public string LexText;
        public int LexValue;
        private string CurrentLineText;

        public Lexer(TextReader input)
        {
            CurrentLineText = "";
            inputReader = input;
            keywordsMap = new Dictionary<string, Tok>();
            InitKeywords();
            row = 1; col = 0;
            NextCh();
            NextLexem();
        }

        private void PassSpaces()
        {
            while (char.IsWhiteSpace(currentCh))
                NextCh();
        }

        private void InitKeywords()
        {
            // TODO: add keywords
        }

        public string FinishCurrentLine()
        {
            return CurrentLineText + inputReader.ReadLine();
        }

        private void LexError(string message)
        {
            throw new LexerException(message);
        }

        private void NextCh()
        {
            LexText += currentCh;
            var nextChar = inputReader.Read();
            if (nextChar != -1)
            {
                currentCh = (char)nextChar;
                if (currentCh != '\n')
                {
                    col += 1;
                    CurrentLineText += currentCh;
                }
                else
                {
                    row += 1;
                    col = 0;
                    CurrentLineText = "";
                }
            }
            else
            {
                currentCh = (char)0;
            }
        }

        public void NextLexem()
        {
            PassSpaces();
            LexText = "";
            LexRow = row;
            LexCol = col;

            if (currentCh == '{')
            {
                NextCh();
                LexKind = Tok.LBRACE;
            }
            else if (currentCh == '}')
            {
                NextCh();
                LexKind = Tok.RBRACE;
            }
            else if (currentCh == '(')
            {
                NextCh();
                LexKind = Tok.LPAREN;
            }
            else if (currentCh == ')')
            {
                NextCh();
                LexKind = Tok.RPAREN;
            }
            else if (currentCh == ',')
            {
                NextCh();
                LexKind = Tok.COMMA;
            }
            else if (currentCh == ';')
            {
                NextCh();
                LexKind = Tok.SEMICOLON;
            }
            else if (char.IsLetter(currentCh))
            {
                while (char.IsLetterOrDigit(currentCh))
                    NextCh();
                if (keywordsMap.ContainsKey(LexText))
                    LexKind = keywordsMap[LexText];
                else
                    LexKind = Tok.ID;
            }
            else if (char.IsDigit(currentCh))
            {
                while (char.IsDigit(currentCh))
                    NextCh();
                LexValue = Int32.Parse(LexText);
                LexKind = Tok.INUM;
            }
            else if ((int)currentCh == 0)
            {
                LexKind = Tok.EOF;
            }
            else
            {
                LexError("bad character");
            }
        }

        public string TokToString(Tok t)
        {
            var result = t.ToString();
            switch (t)
            {
                case Tok.ID:
                    result += ' ' + LexText;
                    break;
                case Tok.INUM:
                    result += ' ' + LexValue.ToString();
                    break;
            }
            return result;
        }
    }
}