using System.Globalization;

namespace MpkTask8;

public sealed class Parser
{
    private static readonly HashSet<string> Keywords = new(StringComparer.Ordinal)
    {
        "begin", "end", "cycle", "var", "write", "if", "then", "else",
        "while", "do", "repeat", "until", "div", "mod"
    };

    private readonly List<Token> tokens;
    private int position;

    public Parser(string source)
    {
        tokens = Tokenize(source);
    }

    public Statement ParseProgram()
    {
        var statement = ParseStatement();
        Expect(TokenKind.End);
        return statement;
    }

    private Statement ParseStatement()
    {
        if (Match("begin")) return ParseBlock();
        if (Match("var")) return ParseVariableDeclaration();
        if (Match("cycle")) return new CycleStatement(ParseExpression(), ParseStatement());
        if (Match("if"))
        {
            var condition = ParseExpression();
            Expect("then");
            var thenBranch = ParseStatement();
            var elseBranch = Match("else") ? ParseStatement() : null;
            return new IfStatement(condition, thenBranch, elseBranch);
        }
        if (Match("while"))
        {
            var condition = ParseExpression();
            Expect("do");
            return new WhileStatement(condition, ParseStatement());
        }
        if (Match("repeat")) return ParseRepeat();
        if (Match("write"))
        {
            Expect("(");
            var value = ParseExpression();
            Expect(")");
            return new WriteStatement(value);
        }

        var name = ExpectIdentifier();
        Expect(":=");
        return new AssignmentStatement(name, ParseExpression());
    }

    private Statement ParseBlock()
    {
        var statements = new List<Statement>();
        if (Is("end")) throw Error("блок должен содержать хотя бы один оператор");
        while (!Is("end") && Current.Kind != TokenKind.End)
        {
            statements.Add(ParseStatement());
            if (Is("end")) break;
            Expect(";");
            if (Is("end")) throw Error("блок не может завершаться ';'");
        }
        Expect("end");
        return new BlockStatement(statements);
    }

    private Statement ParseRepeat()
    {
        var statements = new List<Statement>();
        if (Is("until")) throw Error("repeat должен содержать хотя бы один оператор");
        while (!Is("until") && Current.Kind != TokenKind.End)
        {
            statements.Add(ParseStatement());
            if (Is("until")) break;
            Expect(";");
            if (Is("until")) throw Error("repeat не может завершаться ';' перед until");
        }
        Expect("until");
        return new RepeatStatement(statements, ParseExpression());
    }

    private Statement ParseVariableDeclaration()
    {
        var names = new List<string> { ExpectIdentifier() };
        while (Match(",")) names.Add(ExpectIdentifier());
        return new VariableDeclarationStatement(names);
    }

    private Expression ParseExpression()
    {
        var expression = ParseTerm();
        while (Is("+") || Is("-"))
        {
            var operation = Advance().Text;
            expression = new BinaryExpression(operation, expression, ParseTerm());
        }
        return expression;
    }

    private Expression ParseTerm()
    {
        var expression = ParseFactor();
        while (Is("*") || Is("/") || Is("div") || Is("mod"))
        {
            var operation = Advance().Text;
            expression = new BinaryExpression(operation, expression, ParseFactor());
        }
        return expression;
    }

    private Expression ParseFactor()
    {
        if (Match("-")) return new UnaryExpression('-', ParseFactor());
        if (Match("+")) return ParseFactor();
        if (Match("("))
        {
            var expression = ParseExpression();
            Expect(")");
            return expression;
        }
        if (Current.Kind == TokenKind.Integer)
        {
            var token = Advance();
            return new IntegerExpression(int.Parse(token.Text, CultureInfo.InvariantCulture));
        }
        return new VariableExpression(ExpectIdentifier());
    }

    private string ExpectIdentifier()
    {
        if (Current.Kind != TokenKind.Identifier) throw Error("ожидался идентификатор");
        return Advance().Text;
    }

    private bool Is(string text) => Current.Text == text;
    private bool Match(string text)
    {
        if (!Is(text)) return false;
        Advance();
        return true;
    }

    private void Expect(string text)
    {
        if (!Match(text)) throw Error($"ожидалось '{text}', получено '{Current.Text}'");
    }

    private void Expect(TokenKind kind)
    {
        if (Current.Kind != kind) throw Error("лишний текст после программы");
        Advance();
    }

    private Token Advance() => tokens[position++];
    private Token Current => tokens[position];
    private Exception Error(string message) => new FormatException($"{message} (строка {Current.Line}, столбец {Current.Column})");

    private static List<Token> Tokenize(string source)
    {
        var result = new List<Token>();
        var index = 0;
        var line = 1;
        var column = 1;
        while (index < source.Length)
        {
            var current = source[index];
            if (char.IsWhiteSpace(current))
            {
                if (current == '\n')
                {
                    line++;
                    column = 1;
                }
                else column++;
                index++;
                continue;
            }

            var start = index;
            var startColumn = column;
            TokenKind kind;
            if (char.IsLetter(current) || current == '_')
            {
                index++;
                while (index < source.Length && (char.IsLetterOrDigit(source[index]) || source[index] == '_')) index++;
                kind = TokenKind.Identifier;
            }
            else if (char.IsDigit(current))
            {
                index++;
                while (index < source.Length && char.IsDigit(source[index])) index++;
                kind = TokenKind.Integer;
            }
            else if (current == ':' && index + 1 < source.Length && source[index + 1] == '=')
            {
                index += 2;
                kind = TokenKind.Symbol;
            }
            else if (";(),+-*/".Contains(current))
            {
                index++;
                kind = TokenKind.Symbol;
            }
            else throw new FormatException($"неизвестный символ '{current}' (строка {line}, столбец {column})");

            var text = source[start..index];
            if (kind == TokenKind.Identifier && Keywords.Contains(text))
                kind = TokenKind.Keyword;
            result.Add(new Token(text, kind, line, startColumn));
            column += index - start;
        }
        result.Add(new Token("<конец>", TokenKind.End, line, column));
        return result;
    }

    private enum TokenKind { Identifier, Keyword, Integer, Symbol, End }
    private sealed record Token(string Text, TokenKind Kind, int Line, int Column);
}
