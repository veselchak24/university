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
        private Lexer l;

        public Parser(Lexer lexer)
        {
            l = lexer;
        }

        public void Progr()
        {
            throw new NotImplementedException();
        }

        public void Block()
        {
            throw new NotImplementedException();
        }

        public void StmtList()
        {
            throw new NotImplementedException();
        }

        public void Stmt()
        {
            throw new NotImplementedException();
        }

        public void Expr()
        {
            throw new NotImplementedException();
        }

        public void SyntaxError(string message)
        {
            var errorMessage = "Syntax error in line " + l.LexRow + ":\n";
            errorMessage += l.FinishCurrentLine() + "\n";
            errorMessage += new string(' ', l.LexCol - 1) + "^\n";
            if (message != "")
                errorMessage += message;
            throw new ParserException(errorMessage);
        }
    }
}
