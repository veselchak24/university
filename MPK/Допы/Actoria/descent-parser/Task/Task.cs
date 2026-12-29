using System;
using SimpleLexer;

namespace SimpleParser
{
    public class ParserException : Exception
    {
        public ParserException(string msg) : base(msg) { }
    }

    public class Parser
    {
        private readonly Lexer l;
        private Tok Kind => l.LexKind;
        public Parser(Lexer lexer) { l = lexer; }

        private bool Match(Tok kind)
        {
            if (Kind != kind) return false;
            l.NextLexem();
            return true;
        }

        private void Expect(Tok kind)
        {
            if (!Match(kind)) SyntaxError("Ожидался " + kind + ", получен " + Kind);
        }

        public void Progr()
        {
            while (Kind != Tok.EOF) Declaration(true);
        }

        private void Declaration(bool allowModule)
        {
            if (allowModule && Match(Tok.MODULE))
            {
                Expect(Tok.ID); Expect(Tok.LBRACE);
                while (Kind != Tok.RBRACE && Kind != Tok.EOF)
                {
                    if (Match(Tok.IMPORT) || Match(Tok.EXPORT)) Expect(Tok.ID);
                    else Declaration(false);
                }
                Expect(Tok.RBRACE);
            }
            else if (Match(Tok.ACTOR))
            {
                Expect(Tok.ID); Expect(Tok.LBRACE); Expect(Tok.RECEIVE); Expect(Tok.LBRACE);
                while (Match(Tok.CASE))
                {
                    Pattern();
                    Expect(Tok.ARROW);
                    StmtList();
                }
                Expect(Tok.RBRACE); Expect(Tok.RBRACE);
            }
            else if (Match(Tok.SUPERVISE))
            {
                Expect(Tok.ID); Expect(Tok.LBRACE); Expect(Tok.STRATEGY); Expect(Tok.ID);
                while (Match(Tok.CHILD))
                {
                    Expect(Tok.ID); Expect(Tok.LBRACE); Expect(Tok.RESTART);
                    Expect(Tok.ID); Expect(Tok.RBRACE);
                }
                Expect(Tok.RBRACE);
            }
            else if (Match(Tok.FN))
            {
                Expect(Tok.ID); Expect(Tok.LPAREN); Parameters(); Expect(Tok.RPAREN);
                Expect(Tok.COLON); Type(); Expect(Tok.ASSIGN); Expr();
            }
            else if (Match(Tok.TYPE))
            {
                Expect(Tok.ID); Expect(Tok.ASSIGN); Variant();
                while (Match(Tok.BAR)) Variant();
            }
            else SyntaxError("Ожидалось объявление");
        }

        private void Type()
        {
            if (Match(Tok.LPAREN))
            {
                Type(); while (Match(Tok.COMMA)) Type();
                Expect(Tok.RPAREN);
            }
            else Expect(Tok.ID);
        }

        private void Variant()
        {
            Expect(Tok.ID);
            if (Match(Tok.LPAREN))
            {
                Type(); while (Match(Tok.COMMA)) Type();
                Expect(Tok.RPAREN);
            }
        }

        private void Parameters()
        {
            if (Kind == Tok.RPAREN) return;
            do
            {
                Expect(Tok.ID);
                if (Match(Tok.COLON)) Type();
            } while (Match(Tok.COMMA));
        }

        private void Pattern()
        {
            if (Match(Tok.LBRACKET))
            {
                if (Kind != Tok.RBRACKET)
                {
                    Pattern(); while (Match(Tok.COMMA)) Pattern();
                }
                Expect(Tok.RBRACKET);
            }
            else
            {
                Expect(Tok.ID);
                if (Match(Tok.LPAREN))
                {
                    if (Kind != Tok.RPAREN) { Pattern(); while (Match(Tok.COMMA)) Pattern(); }
                    Expect(Tok.RPAREN);
                }
            }
        }

        public void Block()
        {
            Expect(Tok.LBRACE);
            if (Kind != Tok.RBRACE) StmtList();
            Expect(Tok.RBRACE);
        }

        public void StmtList()
        {
            Stmt();
            while (Match(Tok.SEMICOLON))
            {
                if (Kind == Tok.RBRACE || Kind == Tok.CASE) break;
                Stmt();
            }
        }

        public void Stmt()
        {
            if (Kind == Tok.LBRACE) { Block(); return; }
            if (Match(Tok.LET)) { Expect(Tok.ID); Expect(Tok.ASSIGN); Expr(); return; }
            Expr();
        }

        private static int Precedence(Tok kind)
        {
            switch (kind)
            {
                case Tok.OR: return 1;
                case Tok.AND: return 2;
                case Tok.EQ: case Tok.NEQ: case Tok.LT: case Tok.GT: case Tok.LEQ: case Tok.GEQ: return 3;
                case Tok.PLUS: case Tok.MINUS: return 4;
                case Tok.MULT: case Tok.DIV: return 5;
                default: return 0;
            }
        }

        public void Expr() => Expression(1);

        private void Expression(int min)
        {
            Primary();
            while (Precedence(Kind) >= min)
            {
                int precedence = Precedence(Kind);
                l.NextLexem();
                Expression(precedence + 1);
            }
        }

        private void Primary()
        {
            if (Match(Tok.NOT) || Match(Tok.MINUS)) { Expression(6); return; }
            if (Match(Tok.IF))
            {
                Expr(); Expect(Tok.THEN); Expr();
                if (Match(Tok.ELSE)) Expr();
                return;
            }
            if (Match(Tok.MATCH))
            {
                Expr(); Expect(Tok.LBRACE);
                while (Match(Tok.CASE)) { Pattern(); Expect(Tok.ARROW); StmtList(); }
                Expect(Tok.RBRACE); return;
            }
            if (Match(Tok.FN))
            {
                Expect(Tok.LPAREN); Parameters(); Expect(Tok.RPAREN); Expect(Tok.ARROW); Expr(); return;
            }
            if (Match(Tok.LBRACKET))
            {
                if (Kind != Tok.RBRACKET) { Expr(); while (Match(Tok.COMMA)) Expr(); }
                Expect(Tok.RBRACKET); return;
            }
            if (Match(Tok.LPAREN)) { Expr(); Expect(Tok.RPAREN); return; }
            if (Match(Tok.INUM) || Match(Tok.RNUM) || Match(Tok.STRING)) return;
            if (Match(Tok.SEND))
            {
                Expect(Tok.LPAREN); Expr(); Expect(Tok.COMMA); Expr(); Expect(Tok.RPAREN);
                return;
            }
            if (Match(Tok.SPAWN) || Match(Tok.BECOME))
            {
                Expect(Tok.LPAREN); Expr(); Expect(Tok.RPAREN);
                return;
            }
            if (Match(Tok.STOP))
            {
                if (Match(Tok.LPAREN))
                {
                    if (Kind != Tok.RPAREN) Expr();
                    Expect(Tok.RPAREN);
                }
                return;
            }
            if (Match(Tok.SELF))
            {
                if (Match(Tok.LPAREN)) Expect(Tok.RPAREN);
                return;
            }
            if (Match(Tok.ID))
            {
                if (Match(Tok.LPAREN))
                {
                    if (Kind != Tok.RPAREN) { Expr(); while (Match(Tok.COMMA)) Expr(); }
                    Expect(Tok.RPAREN);
                }
                return;
            }
            SyntaxError("Ожидалось выражение");
        }

        public void SyntaxError(string message)
        {
            throw new ParserException($"Синтаксическая ошибка ({l.LexRow}:{l.LexCol}): {message}\n{l.FinishCurrentLine()}");
        }
    }
}