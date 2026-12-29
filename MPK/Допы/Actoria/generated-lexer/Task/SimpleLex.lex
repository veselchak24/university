%using ScannerHelper;
%namespace SimpleScanner

Alpha   [a-zA-Z_]
Digit   [0-9]
AlphaDigit {Alpha}|{Digit}
INTNUM  {Digit}+
REALNUM {INTNUM}\.{INTNUM}
ID      {Alpha}{AlphaDigit}*

%x COMMENT

%{
  public int LexValueInt;
  public double LexValueDouble;
  public int commentDepth = 0;
  public System.Collections.Generic.List<string> CommentIds = new System.Collections.Generic.List<string>();
%}

%%

"%".*                    { }                              // line comment, % to end of line

<INITIAL>"{-"            { commentDepth = 1; BEGIN(COMMENT); }
<COMMENT>"{-"            { commentDepth++; }
<COMMENT>"-}"            { commentDepth--; if (commentDepth == 0) BEGIN(INITIAL); }
<COMMENT>{ID}            { CommentIds.Add(yytext); }                              // identifiers inside comments
<COMMENT>.|\n            { }                              // any other char inside comment
<COMMENT><<EOF>>         { throw new System.IO.InvalidDataException("Незакрытый комментарий"); }                              // unclosed comment - student's problem

{INTNUM}                 {
  LexValueInt = int.Parse(yytext);
  return (int)Tok.INUM;
}

{REALNUM}                {
  LexValueDouble = double.Parse(yytext, System.Globalization.CultureInfo.InvariantCulture);
  return (int)Tok.RNUM;
}

\"([^\"\\\r\n]|\\.)*\"         { return (int)Tok.STRING; }

actor        { return (int)Tok.ACTOR; }
receive      { return (int)Tok.RECEIVE; }
case         { return (int)Tok.CASE; }
send         { return (int)Tok.SEND; }
spawn        { return (int)Tok.SPAWN; }
self         { return (int)Tok.SELF; }
become       { return (int)Tok.BECOME; }
stop         { return (int)Tok.STOP; }
type         { return (int)Tok.TYPE; }
match        { return (int)Tok.MATCH; }
module       { return (int)Tok.MODULE; }
import       { return (int)Tok.IMPORT; }
export       { return (int)Tok.EXPORT; }
supervise    { return (int)Tok.SUPERVISE; }
strategy     { return (int)Tok.STRATEGY; }
child        { return (int)Tok.CHILD; }
restart      { return (int)Tok.RESTART; }
try          { return (int)Tok.TRY; }
catch        { return (int)Tok.CATCH; }
fn           { return (int)Tok.FN; }
let          { return (int)Tok.LET; }
if           { return (int)Tok.IF; }
else         { return (int)Tok.ELSE; }
and          { return (int)Tok.AND; }
or           { return (int)Tok.OR; }
not          { return (int)Tok.NOT; }

"=>"         { return (int)Tok.ARROW; }
"->"         { return (int)Tok.ARROW2; }
"::"         { return (int)Tok.COLONCOLON; }
"<="         { return (int)Tok.LEQ; }
">="         { return (int)Tok.GEQ; }
"=="         { return (int)Tok.EQ; }
"!="         { return (int)Tok.NEQ; }
"+"          { return (int)Tok.PLUS; }
"-"          { return (int)Tok.MINUS; }
"*"          { return (int)Tok.MULT; }
"/"          { return (int)Tok.DIV; }
"<"          { return (int)Tok.LT; }
">"          { return (int)Tok.GT; }
":="         { return (int)Tok.ASSIGN; }
"="          { return (int)Tok.ASSIGN; }
":"          { return (int)Tok.COLON; }
"|"          { return (int)Tok.BAR; }
"("          { return (int)Tok.LPAREN; }
")"          { return (int)Tok.RPAREN; }
"{"          { return (int)Tok.LBRACE; }
"}"          { return (int)Tok.RBRACE; }
"["          { return (int)Tok.LBRACKET; }
"]"          { return (int)Tok.RBRACKET; }
","          { return (int)Tok.COMMA; }
";"          { return (int)Tok.SEMICOLON; }

[ \t\r\n]+          { }                                  // whitespace

{ID}          { return (int)Tok.ID; }

.             { LexError(); return 0; }

%%

public void LexError()
{
    throw new System.IO.InvalidDataException(
        string.Format("Лексическая ошибка ({0},{1}): {2}", yyline, yycol, yytext));
}

public string TokToString(Tok tok)
{
    switch (tok)
    {
        case Tok.ID:
            return tok + " " + yytext;
        case Tok.INUM:
            return tok + " " + LexValueInt;
        case Tok.RNUM:
            return tok + " " + LexValueDouble;
        case Tok.STRING:
            return tok + " " + yytext;
        default:
            return tok + "";
    }
}