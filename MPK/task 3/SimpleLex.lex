%using ScannerHelper;
%namespace SimpleScanner

%x COMMENT

Alpha       [a-zA-Z_]
Digit       [0-9]
AlphaDigit  {Alpha}|{Digit}
INTNUM      {Digit}+
REALNUM     {INTNUM}\.{INTNUM}
ID          {Alpha}{AlphaDigit}*
Whitespace  [ \t\r\n]+
DotChr      [^\r\n]
OneLineCmnt \/\/{DotChr}*

%{
  public int LexValueInt;
  public double LexValueDouble;
  public string LexValueString = string.Empty;
  public string ErrorText = string.Empty;
  public List<string> CommentIdentifiers = new List<string>();
  public List<string> Errors = new List<string>();
  private int CommentLastLine;
  private int CommentLastColumn;

  private void AddLexError(string message)
  {
    Errors.Add(string.Format("({0},{1}): {2}", yyline, yycol + 1, message));
  }

  private void RememberCommentPosition()
  {
    for (var i = 0; i < yytext.Length; i++)
    {
      if (yytext[i] != '\r' && yytext[i] != '\n')
      {
        CommentLastLine = yyline;
        CommentLastColumn = yycol + i + 1;
      }
    }
  }
%}

%%

{Whitespace} { }
{OneLineCmnt} { }

"{" {
  CommentLastLine = yyline;
  CommentLastColumn = yycol + 1;
  BEGIN(COMMENT);
}

{REALNUM} {
  LexValueDouble = double.Parse(yytext, CultureInfo.InvariantCulture);
  return (int)Tok.RNUM;
}

{INTNUM} {
  if (!int.TryParse(yytext, NumberStyles.None, CultureInfo.InvariantCulture, out LexValueInt))
  {
    ErrorText = yytext;
    AddLexError("Целое число выходит за диапазон Int32");
    return (int)Tok.ERROR;
  }
  return (int)Tok.INUM;
}

begin { return (int)Tok.BEGIN; }
end { return (int)Tok.END; }
cycle { return (int)Tok.CYCLE; }

{ID} {
  return (int)Tok.ID;
}

\'[^'\r\n]*\' {
  LexValueString = yytext.Substring(1, yytext.Length - 2);
  return (int)Tok.STRING;
}

":=" { return (int)Tok.ASSIGN; }
":" { return (int)Tok.COLON; }
";" { return (int)Tok.SEMICOLON; }

<COMMENT>"}" {
  BEGIN(INITIAL);
}

<COMMENT>{ID} {
  CommentIdentifiers.Add(yytext);
  RememberCommentPosition();
}

<COMMENT>[^}] {
  RememberCommentPosition();
}

<COMMENT><<EOF>> {
  ErrorText = "незакрытый комментарий";
  Errors.Add(string.Format("({0},{1}): Незакрытый многострочный комментарий", CommentLastLine, CommentLastColumn));
  BEGIN(INITIAL);
  return (int)Tok.ERROR;
}

[^ \t\r\n] {
  ErrorText = yytext;
  AddLexError("Неизвестный символ " + yytext);
  return (int)Tok.ERROR;
}

<<EOF>> { return (int)Tok.EOF; }

%%

public string TokToString(Tok tok)
{
  switch (tok)
  {
    case Tok.ID:
      return tok + " " + yytext;
    case Tok.INUM:
      return tok + " " + LexValueInt.ToString(CultureInfo.InvariantCulture);
    case Tok.RNUM:
      return tok + " " + LexValueDouble.ToString(CultureInfo.InvariantCulture);
    case Tok.STRING:
      return tok + " " + LexValueString;
    case Tok.ERROR:
      return tok + " " + ErrorText;
    default:
      return tok.ToString();
  }
}
