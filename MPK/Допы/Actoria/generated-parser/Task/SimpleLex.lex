%using SimpleParser;
%using QUT.Gppg;
%using System.Linq;

%namespace SimpleScanner

Alpha     [a-zA-Z_]
Digit     [0-9]
AlphaDigit {Alpha}|{Digit}
INTNUM    {Digit}+
REALNUM   {INTNUM}\.{INTNUM}
ID        {Alpha}{AlphaDigit}*

%x COMMENT

%{
  public int LexValueInt;
  public double LexValueDouble;
  public string LexValueString;
  public int commentDepth;
%}

%%

%.*                       { }

<INITIAL>"{-"                { commentDepth = 1; BEGIN(COMMENT); }
<COMMENT>"{-"                { commentDepth++; }
<COMMENT>"-}"                { commentDepth--; if (commentDepth == 0) BEGIN(INITIAL); }
<COMMENT>.|\n                { }
<COMMENT><<EOF>>             { throw new LexException("Незакрытый комментарий"); }

{INTNUM}        { LexValueInt = int.Parse(yytext); return (int)Tokens.INUM; }

{REALNUM}       { LexValueDouble = double.Parse(yytext, System.Globalization.CultureInfo.InvariantCulture); return (int)Tokens.RNUM; }

\"(\\.|[^\"\\])*\" { LexValueString = yytext.Substring(1, yytext.Length - 2); return (int)Tokens.STRING; }

actor           { return (int)Tokens.ACTOR; }
receive         { return (int)Tokens.RECEIVE; }
case            { return (int)Tokens.CASE; }
send            { return (int)Tokens.SEND; }
spawn           { return (int)Tokens.SPAWN; }
self            { return (int)Tokens.SELF; }
become          { return (int)Tokens.BECOME; }
stop            { return (int)Tokens.STOP; }
module          { return (int)Tokens.MODULE; }
import          { return (int)Tokens.IMPORT; }
export          { return (int)Tokens.EXPORT; }
supervise       { return (int)Tokens.SUPERVISE; }
strategy        { return (int)Tokens.STRATEGY; }
child           { return (int)Tokens.CHILD; }
restart         { return (int)Tokens.RESTART; }
try             { return (int)Tokens.TRY; }
catch           { return (int)Tokens.CATCH; }
fn              { return (int)Tokens.FN; }
let             { return (int)Tokens.LET; }
if              { return (int)Tokens.IF; }
then            { return (int)Tokens.THEN; }
else            { return (int)Tokens.ELSE; }
type            { return (int)Tokens.TYPE; }
match           { return (int)Tokens.MATCH; }
and             { return (int)Tokens.AND; }
or              { return (int)Tokens.OR; }
not             { return (int)Tokens.NOT; }

"=>"            { return (int)Tokens.ARROW; }
"->"            { return (int)Tokens.ARROW2; }
"::"            { return (int)Tokens.COLONCOLON; }
"<="            { return (int)Tokens.LEQ; }
">="            { return (int)Tokens.GEQ; }
"=="            { return (int)Tokens.EQ; }
"!="            { return (int)Tokens.NEQ; }

{ID}            { int res = ScannerHelper.GetIDToken(yytext); return res; }

":="            { return (int)Tokens.ASSIGN; }
"="             { return (int)Tokens.ASSIGN; }
"|"             { return (int)Tokens.BAR; }
"{"             { return (int)Tokens.LBRACE; }
"}"             { return (int)Tokens.RBRACE; }
"("             { return (int)Tokens.LPAREN; }
")"             { return (int)Tokens.RPAREN; }
"["             { return (int)Tokens.LBRACKET; }
"]"             { return (int)Tokens.RBRACKET; }
","             { return (int)Tokens.COMMA; }
";"             { return (int)Tokens.SEMICOLON; }
":"             { return (int)Tokens.COLON; }
"+"             { return (int)Tokens.PLUS; }
"-"             { return (int)Tokens.MINUS; }
"*"             { return (int)Tokens.MULT; }
"/"             { return (int)Tokens.DIV; }
"<"             { return (int)Tokens.LT; }
">"             { return (int)Tokens.GT; }

[ \t\r\n]+      { }

.               { LexError(); return 0; }

%{
  yylloc = new LexLocation(tokLin, tokCol, tokELin, tokECol);
%}

%%

public override void yyerror(string format, params object[] args)
{
  var ww = args.Skip(1).Cast<string>().ToArray();
  string errorMsg = string.Format("({0},{1}):  {2},   {3}", yyline, yycol, args[0], string.Join("  ", ww));
  throw new SyntaxException(errorMsg);
}

public void LexError()
{
    string errorMsg = string.Format("({0},{1}):   {2}", yyline, yycol, yytext);
    throw new LexException(errorMsg);
}

class ScannerHelper
{
  private static Dictionary<string,int> keywords;

  static ScannerHelper()
  {
    keywords = new Dictionary<string,int>();
    keywords.Add("actor",(int)Tokens.ACTOR);
    keywords.Add("receive",(int)Tokens.RECEIVE);
    keywords.Add("case",(int)Tokens.CASE);
    keywords.Add("send",(int)Tokens.SEND);
    keywords.Add("spawn",(int)Tokens.SPAWN);
    keywords.Add("self",(int)Tokens.SELF);
    keywords.Add("become",(int)Tokens.BECOME);
    keywords.Add("stop",(int)Tokens.STOP);
    keywords.Add("module",(int)Tokens.MODULE);
    keywords.Add("import",(int)Tokens.IMPORT);
    keywords.Add("export",(int)Tokens.EXPORT);
    keywords.Add("supervise",(int)Tokens.SUPERVISE);
    keywords.Add("strategy",(int)Tokens.STRATEGY);
    keywords.Add("child",(int)Tokens.CHILD);
    keywords.Add("restart",(int)Tokens.RESTART);
    keywords.Add("try",(int)Tokens.TRY);
    keywords.Add("catch",(int)Tokens.CATCH);
    keywords.Add("fn",(int)Tokens.FN);
    keywords.Add("let",(int)Tokens.LET);
    keywords.Add("if",(int)Tokens.IF);
    keywords.Add("then",(int)Tokens.THEN);
    keywords.Add("else",(int)Tokens.ELSE);
    keywords.Add("type",(int)Tokens.TYPE);
    keywords.Add("match",(int)Tokens.MATCH);
    keywords.Add("and",(int)Tokens.AND);
    keywords.Add("or",(int)Tokens.OR);
    keywords.Add("not",(int)Tokens.NOT);
  }
  public static int GetIDToken(string s)
  {
    if (keywords.ContainsKey(s))
      return keywords[s];
    else
      return (int)Tokens.ID;
  }
}