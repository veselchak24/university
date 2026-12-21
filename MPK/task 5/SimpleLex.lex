%using SimpleParser;
%using QUT.Gppg;
%using System.Linq;
%namespace SimpleScanner
%visibility internal

Alpha       [a-zA-Z_]
Digit       [0-9]
AlphaDigit  {Alpha}|{Digit}
INTNUM      {Digit}+
REALNUM     {INTNUM}\.{INTNUM}
ID          {Alpha}{AlphaDigit}*

%%

[ \t\r\n]+                 { }
{REALNUM}                 { return (int)Tokens.RNUM; }
{INTNUM}                  { return (int)Tokens.INUM; }
{ID}                      { return ScannerHelper.GetIDToken(yytext); }
":="                      { return (int)Tokens.ASSIGN; }
";"                       { return (int)Tokens.SEMICOLON; }
","                       { return (int)Tokens.COMMA; }
"+"                       { return (int)Tokens.PLUS; }
"-"                       { return (int)Tokens.MINUS; }
"*"                       { return (int)Tokens.MULTIPLY; }
"/"                       { return (int)Tokens.DIVIDE; }
"("                       { return (int)Tokens.LEFT_PAREN; }
")"                       { return (int)Tokens.RIGHT_PAREN; }
[^ \t\r\n]               { LexError(); }

%%

public override void yyerror(string format, params object[] args)
{
  var message = format
    .Replace("Syntax error, unexpected ", "Синтаксическая ошибка: встречено ")
    .Replace(", expecting ", ", ожидалось ")
    .Replace(", or ", " или ");
  throw new SyntaxException(string.Format("({0},{1}): {2}", yyline, yycol, message));
}

public void LexError()
{
  throw new LexException(string.Format("({0},{1}): неизвестный символ {2}", yyline, yycol, yytext));
}

internal static class ScannerHelper
{
  private static readonly Dictionary<string, int> Keywords = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
  {
    ["begin"] = (int)Tokens.BEGIN,
    ["end"] = (int)Tokens.END,
    ["cycle"] = (int)Tokens.CYCLE,
    ["while"] = (int)Tokens.WHILE,
    ["do"] = (int)Tokens.DO,
    ["repeat"] = (int)Tokens.REPEAT,
    ["until"] = (int)Tokens.UNTIL,
    ["for"] = (int)Tokens.FOR,
    ["to"] = (int)Tokens.TO,
    ["write"] = (int)Tokens.WRITE,
    ["if"] = (int)Tokens.IF,
    ["then"] = (int)Tokens.THEN,
    ["else"] = (int)Tokens.ELSE,
    ["var"] = (int)Tokens.VAR
  };

  public static int GetIDToken(string text)
  {
    return Keywords.TryGetValue(text, out int token) ? token : (int)Tokens.ID;
  }
}
