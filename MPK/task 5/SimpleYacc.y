%{
  public Parser(AbstractScanner<int, LexLocation> scanner) : base(scanner) { }
%}

%output = SimpleYacc.cs
%namespace SimpleParser
%visibility internal

%token BEGIN END CYCLE INUM RNUM ID ASSIGN SEMICOLON COMMA
%token WHILE DO REPEAT UNTIL FOR TO WRITE IF THEN ELSE VAR
%token PLUS MINUS MULTIPLY DIVIDE LEFT_PAREN RIGHT_PAREN

%nonassoc THEN
%nonassoc ELSE

%%

progr
  : block
  ;

stlist
  : statement
  | stlist SEMICOLON statement
  ;

statement
  : assign
  | block
  | CYCLE expr statement
  | WHILE expr DO statement
  | REPEAT stlist UNTIL expr
  | FOR ID ASSIGN expr TO expr DO statement
  | WRITE LEFT_PAREN expr RIGHT_PAREN
  | IF expr THEN statement %prec THEN
  | IF expr THEN statement ELSE statement
  | VAR idlist
  ;

idlist
  : ID
  | idlist COMMA ID
  ;

assign
  : ID ASSIGN expr
  ;

block
  : BEGIN stlist END
  ;

expr
  : term
  | expr PLUS term
  | expr MINUS term
  ;

term
  : factor
  | term MULTIPLY factor
  | term DIVIDE factor
  ;

factor
  : ID
  | INUM
  | LEFT_PAREN expr RIGHT_PAREN
  ;

%%
