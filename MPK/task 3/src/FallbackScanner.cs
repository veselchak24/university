using System.Globalization;
using System.Text;
using ScannerHelper;

namespace SimpleScanner;

public sealed class Scanner
{
    private readonly string source;
    private int position;
    private int line;
    private int column;

    public string yytext = string.Empty;
    public int yyline;
    public int yycol;
    public int LexValueInt;
    public double LexValueDouble;
    public string LexValueString = string.Empty;
    public string ErrorText = string.Empty;
    public List<string> CommentIdentifiers { get; } = new();
    public List<string> Errors { get; } = new();

    public Scanner(Stream input)
    {
        using var reader = new StreamReader(input, Encoding.UTF8, true, leaveOpen: true);
        source = reader.ReadToEnd();
    }

    public int yylex()
    {
        SkipWhitespaceAndLineComments();

        while (position < source.Length && source[position] == '{')
        {
            if (!SkipBlockComment())
                return (int)Tok.ERROR;
            SkipWhitespaceAndLineComments();
        }

        if (position >= source.Length)
        {
            yytext = string.Empty;
            return (int)Tok.EOF;
        }

        SetTokenPosition();
        var start = position;
        var current = source[position];

        if (IsIdentifierStart(current))
        {
            Advance();
            while (position < source.Length && IsIdentifierPart(source[position]))
                Advance();

            yytext = source[start..position];
            return yytext switch
            {
                "begin" => (int)Tok.BEGIN,
                "end" => (int)Tok.END,
                "cycle" => (int)Tok.CYCLE,
                _ => (int)Tok.ID
            };
        }

        if (char.IsAsciiDigit(current))
        {
            Advance();
            while (position < source.Length && char.IsAsciiDigit(source[position]))
                Advance();

            var isReal = position + 1 < source.Length && source[position] == '.' &&
                char.IsAsciiDigit(source[position + 1]);
            if (isReal)
            {
                Advance();
                while (position < source.Length && char.IsAsciiDigit(source[position]))
                    Advance();

                yytext = source[start..position];
                LexValueDouble = double.Parse(yytext, CultureInfo.InvariantCulture);
                return (int)Tok.RNUM;
            }

            yytext = source[start..position];
            if (!int.TryParse(yytext, NumberStyles.None, CultureInfo.InvariantCulture, out LexValueInt))
            {
                ErrorText = yytext;
                AddError("Целое число выходит за диапазон Int32");
                return (int)Tok.ERROR;
            }

            return (int)Tok.INUM;
        }

        if (current == '\'')
            return ReadString();

        Advance();
        if (current == ':' && position < source.Length && source[position] == '=')
        {
            Advance();
            yytext = ":=";
            return (int)Tok.ASSIGN;
        }

        yytext = source[start..position];
        return current switch
        {
            ':' => (int)Tok.COLON,
            ';' => (int)Tok.SEMICOLON,
            _ => ReturnUnknownSymbol()
        };
    }

    public string TokToString(Tok tok)
    {
        return tok switch
        {
            Tok.ID => $"{tok} {yytext}",
            Tok.INUM => $"{tok} {LexValueInt.ToString(CultureInfo.InvariantCulture)}",
            Tok.RNUM => $"{tok} {LexValueDouble.ToString(CultureInfo.InvariantCulture)}",
            Tok.STRING => $"{tok} {LexValueString}",
            Tok.ERROR => $"{tok} {ErrorText}",
            _ => tok.ToString()
        };
    }

    private int ReadString()
    {
        var start = position;
        Advance();

        while (position < source.Length && source[position] != '\'' &&
            source[position] != '\r' && source[position] != '\n')
        {
            Advance();
        }

        if (position < source.Length && source[position] == '\'')
        {
            Advance();
            yytext = source[start..position];
            LexValueString = yytext[1..^1];
            return (int)Tok.STRING;
        }

        yytext = source[start..position];
        ErrorText = yytext;
        AddError("Незакрытая строка в апострофах");
        return (int)Tok.ERROR;
    }

    private void SkipWhitespaceAndLineComments()
    {
        while (position < source.Length)
        {
            if (char.IsWhiteSpace(source[position]))
            {
                Advance();
                continue;
            }

            if (source[position] == '/' && position + 1 < source.Length && source[position + 1] == '/')
            {
                while (position < source.Length && source[position] != '\r' && source[position] != '\n')
                    Advance();
                continue;
            }

            break;
        }
    }

    private bool SkipBlockComment()
    {
        SetTokenPosition();
        var start = position;
        var lastContentLine = line;
        var lastContentColumn = column;
        Advance();
        var closed = false;

        while (position < source.Length)
        {
            if (source[position] == '}')
            {
                Advance();
                closed = true;
                break;
            }

            if (IsIdentifierStart(source[position]))
            {
                var identifierStart = position;
                Advance();
                lastContentLine = line;
                lastContentColumn = column - 1;
                while (position < source.Length && IsIdentifierPart(source[position]))
                {
                    Advance();
                    lastContentLine = line;
                    lastContentColumn = column - 1;
                }
                CommentIdentifiers.Add(source[identifierStart..position]);
                continue;
            }

            if (source[position] is not ('\r' or '\n'))
            {
                lastContentLine = line;
                lastContentColumn = column;
            }
            Advance();
        }

        if (!closed)
        {
            yytext = source[start..position];
            ErrorText = "незакрытый комментарий";
            AddErrorAt(lastContentLine, lastContentColumn, "Незакрытый многострочный комментарий");
            return false;
        }

        return true;
    }

    private int ReturnUnknownSymbol()
    {
        ErrorText = yytext;
        AddError("Неизвестный символ " + yytext);
        return (int)Tok.ERROR;
    }

    private void AddError(string message)
    {
        AddErrorAt(yyline, yycol, message);
    }

    private void AddErrorAt(int errorLine, int errorColumn, string message)
    {
        Errors.Add($"({errorLine + 1},{errorColumn + 1}): {message}");
    }

    private void SetTokenPosition()
    {
        yyline = line;
        yycol = column;
    }

    private void Advance()
    {
        var current = source[position++];
        if (current == '\r')
        {
            if (position < source.Length && source[position] == '\n')
                position++;
            line++;
            column = 0;
        }
        else if (current == '\n')
        {
            line++;
            column = 0;
        }
        else
        {
            column++;
        }
    }

    private static bool IsIdentifierStart(char character)
    {
        return character is >= 'a' and <= 'z' or >= 'A' and <= 'Z' or '_';
    }

    private static bool IsIdentifierPart(char character)
    {
        return IsIdentifierStart(character) || char.IsAsciiDigit(character);
    }
}
