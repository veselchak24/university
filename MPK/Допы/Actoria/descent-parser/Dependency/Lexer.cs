using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace SimpleLexer
{
    public class LexerException : System.Exception
    {
        public LexerException(string msg) : base(msg) { }
    }

    public enum Tok
    {
        EOF,
        ID, INUM, RNUM, STRING,
        ACTOR, RECEIVE, CASE, SEND, SPAWN, SELF, BECOME, STOP,
        MODULE, IMPORT, EXPORT, SUPERVISE, STRATEGY, CHILD, RESTART,
        TRY, CATCH, FN, LET, IF, ELSE, TYPE, MATCH,
        AND, OR, NOT,
        ARROW, ARROW2, ASSIGN, BAR, THEN,
        LPAREN, RPAREN, LBRACE, RBRACE, LBRACKET, RBRACKET,
        COMMA, SEMICOLON, COLON, COLONCOLON,
        PLUS, MINUS, MULT, DIV,
        EQ, NEQ, LT, GT, LEQ, GEQ,
        COMMENT,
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
        public double LexValueDouble;
        public string LexValueString;

        private string CurrentLineText;
        private int commentDepth;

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
            keywordsMap["actor"] = Tok.ACTOR;
            keywordsMap["receive"] = Tok.RECEIVE;
            keywordsMap["case"] = Tok.CASE;
            keywordsMap["send"] = Tok.SEND;
            keywordsMap["spawn"] = Tok.SPAWN;
            keywordsMap["self"] = Tok.SELF;
            keywordsMap["become"] = Tok.BECOME;
            keywordsMap["stop"] = Tok.STOP;
            keywordsMap["module"] = Tok.MODULE;
            keywordsMap["import"] = Tok.IMPORT;
            keywordsMap["export"] = Tok.EXPORT;
            keywordsMap["supervise"] = Tok.SUPERVISE;
            keywordsMap["strategy"] = Tok.STRATEGY;
            keywordsMap["child"] = Tok.CHILD;
            keywordsMap["restart"] = Tok.RESTART;
            keywordsMap["try"] = Tok.TRY;
            keywordsMap["catch"] = Tok.CATCH;
            keywordsMap["fn"] = Tok.FN;
            keywordsMap["let"] = Tok.LET;
            keywordsMap["if"] = Tok.IF;
            keywordsMap["else"] = Tok.ELSE;
            keywordsMap["type"] = Tok.TYPE;
            keywordsMap["match"] = Tok.MATCH;
            keywordsMap["then"] = Tok.THEN;
            keywordsMap["import"] = Tok.IMPORT;
            keywordsMap["export"] = Tok.EXPORT;
            keywordsMap["and"] = Tok.AND;
            keywordsMap["or"] = Tok.OR;
            keywordsMap["not"] = Tok.NOT;
        }

        public string FinishCurrentLine()
        {
            return CurrentLineText + inputReader.ReadLine();
        }

        private void LexError(string message)
        {
            System.Text.StringBuilder errorDescription = new System.Text.StringBuilder();
            errorDescription.AppendFormat("Lexical error in line {0}:", row);
            errorDescription.Append("\n");
            errorDescription.Append(FinishCurrentLine());
            errorDescription.Append("\n");
            errorDescription.Append(new String(' ', Math.Max(0, col - 1)) + '^');
            errorDescription.Append("\n");
            if (message != "")
                errorDescription.Append(message);
            throw new LexerException(errorDescription.ToString());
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
SkipComment:
            PassSpaces();
            LexText = "";
            LexRow = row;
            LexCol = col;

            if (currentCh == '%')
            {
                while (currentCh != '\n' && (int)currentCh != 0)
                    NextCh();
                goto SkipComment;
            }
            else if (currentCh == '{' && PeekNext() == '-')
            {
                commentDepth = 1;
                NextCh(); // {
                NextCh(); // -
                while (commentDepth > 0 && (int)currentCh != 0)
                {
                    if (currentCh == '-' && PeekNext() == '}')
                    {
                        NextCh(); NextCh();
                        commentDepth--;
                    }
                    else if (currentCh == '{' && PeekNext() == '-')
                    {
                        NextCh(); NextCh();
                        commentDepth++;
                    }
                    else
                    {
                        NextCh();
                    }
                }
                if (commentDepth != 0) LexError("Незакрытый комментарий");
                goto SkipComment;
            }
            else if (currentCh == '{')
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
            else if (currentCh == '[')
            {
                NextCh();
                LexKind = Tok.LBRACKET;
            }
            else if (currentCh == ']')
            {
                NextCh();
                LexKind = Tok.RBRACKET;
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
            else if (currentCh == '=')
            {
                NextCh();
                if (currentCh == '=')
                {
                    NextCh();
                    LexKind = Tok.EQ;
                }
                else if (currentCh == '>')
                {
                    NextCh();
                    LexKind = Tok.ARROW;
                }
                else
                {
                    LexKind = Tok.ASSIGN;
                }
            }
            else if (currentCh == '|')
            {
                NextCh();
                LexKind = Tok.BAR;
            }
            else if (currentCh == ':')
            {
                NextCh();
                if (currentCh == ':')
                {
                    NextCh();
                    LexKind = Tok.COLONCOLON;
                }
                else
                {
                    LexKind = Tok.COLON;
                }
            }
            else if (currentCh == '-')
            {
                NextCh();
                if (currentCh == '>')
                {
                    NextCh();
                    LexKind = Tok.ARROW2;
                }
                else
                {
                    LexKind = Tok.MINUS;
                }
            }
            else if (currentCh == '+')
            {
                NextCh();
                LexKind = Tok.PLUS;
            }
            else if (currentCh == '*')
            {
                NextCh();
                LexKind = Tok.MULT;
            }
            else if (currentCh == '/')
            {
                NextCh();
                LexKind = Tok.DIV;
            }
            else if (currentCh == '!')
            {
                NextCh();
                if (currentCh == '=')
                {
                    NextCh();
                    LexKind = Tok.NEQ;
                }
                else
                {
                    LexError("!= expected");
                }
            }
            else if (currentCh == '<')
            {
                NextCh();
                if (currentCh == '=')
                {
                    NextCh();
                    LexKind = Tok.LEQ;
                }
                else
                {
                    LexKind = Tok.LT;
                }
            }
            else if (currentCh == '>')
            {
                NextCh();
                if (currentCh == '=')
                {
                    NextCh();
                    LexKind = Tok.GEQ;
                }
                else
                {
                    LexKind = Tok.GT;
                }
            }
            else if (currentCh == '"')
            {
                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                NextCh();
                while (currentCh != '"' && (int)currentCh != 0)
                {
                    if (currentCh == '\\')
                    {
                        NextCh();
                        switch (currentCh)
                        {
                            case 'n': sb.Append('\n'); break;
                            case 't': sb.Append('\t'); break;
                            case '"': sb.Append('"'); break;
                            case '\\': sb.Append('\\'); break;
                            default: sb.Append(currentCh); break;
                        }
                        NextCh();
                    }
                    else
                    {
                        sb.Append(currentCh);
                        NextCh();
                    }
                }
                if ((int)currentCh == 0)
                    LexError("Unterminated string");
                NextCh(); // skip closing "
                LexValueString = sb.ToString();
                LexKind = Tok.STRING;
            }
            else if (char.IsLetter(currentCh) || currentCh == '_')
            {
                while (char.IsLetterOrDigit(currentCh) || currentCh == '_')
                    NextCh();
                if (keywordsMap.ContainsKey(LexText))
                    LexKind = keywordsMap[LexText];
                else
                    LexKind = Tok.ID;
            }
            else if (char.IsDigit(currentCh))
            {
                bool isFloat = false;
                while (char.IsDigit(currentCh))
                    NextCh();
                if (currentCh == '.')
                {
                    int savedCol = col;
                    char savedCh = currentCh;
                    NextCh();
                    if (char.IsDigit(currentCh))
                    {
                        isFloat = true;
                        while (char.IsDigit(currentCh))
                            NextCh();
                    }
                    else
                    {
                        // Not a float, back up
                        currentCh = savedCh;
                        col = savedCol;
                    }
                }
                if (isFloat)
                {
                    LexValueDouble = double.Parse(LexText, System.Globalization.CultureInfo.InvariantCulture);
                    LexKind = Tok.RNUM;
                }
                else
                {
                    LexValue = Int32.Parse(LexText);
                    LexKind = Tok.INUM;
                }
            }
            else if ((int)currentCh == 0)
            {
                LexKind = Tok.EOF;
            }
            else
            {
                LexError("Incorrect symbol " + currentCh);
            }
        }

        private char PeekNext()
        {
            int nextChar = inputReader.Peek();
            return nextChar != -1 ? (char)nextChar : '\0';
        }

        public virtual void ParseToConsole()
        {
            do
            {
                Console.WriteLine(TokToString(LexKind));
                NextLexem();
            } while (LexKind != Tok.EOF);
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
                case Tok.RNUM:
                    result += ' ' + LexValueDouble.ToString();
                    break;
                case Tok.STRING:
                    result += ' ' + LexValueString;
                    break;
            }
            return result;
        }
    }
}