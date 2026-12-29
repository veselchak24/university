%{
    public Parser(AbstractScanner<int, LexLocation> scanner) : base(scanner) { }
%}

%output = SimpleYacc.cs
%namespace SimpleParser

%token ACTOR RECEIVE CASE SEND SPAWN SELF BECOME STOP
%token MODULE IMPORT EXPORT SUPERVISE STRATEGY CHILD RESTART
%token TRY CATCH FN LET IF THEN ELSE TYPE MATCH
%token AND OR NOT
%token ARROW ARROW2 ASSIGN BAR COLONCOLON
%token LPAREN RPAREN LBRACE RBRACE LBRACKET RBRACKET
%token COMMA SEMICOLON COLON
%token PLUS MINUS MULT DIV EQ NEQ LT GT LEQ GEQ
%token INUM RNUM ID STRING

%right ARROW ELSE CATCH
%left OR
%left AND
%nonassoc EQ NEQ LT GT LEQ GEQ
%left PLUS MINUS
%left MULT DIV
%right NOT

%start program
%%

program : topLevel
        ;

topLevel : /* empty */
         | topLevel topItem
         ;

topItem : module
        | declaration
        ;

module : MODULE ID LBRACE moduleBody RBRACE
       ;

moduleBody : /* empty */
           | moduleBody importStmt
           | moduleBody exportStmt
           | moduleBody declaration
           ;

importStmt : IMPORT ID
           ;

exportStmt : EXPORT ID
           ;

declaration : actorDecl
            | fnDecl
            | typeDecl
            | superviseDecl
            ;

actorDecl : ACTOR ID LBRACE RECEIVE LBRACE caseList RBRACE RBRACE
          ;

fnDecl : FN ID LPAREN paramList RPAREN COLON ID ASSIGN expr
       ;

typeDecl : TYPE ID ASSIGN variantList
         ;

superviseDecl : SUPERVISE ID LBRACE strategy childList RBRACE
              ;

strategy : STRATEGY ID
         ;

childList : /* empty */
          | childList CHILD ID LBRACE RESTART ID RBRACE
          ;

caseList : /* empty */
         | caseList CASE pattern ARROW stmtList
         ;

pattern : ID
        | ID LPAREN RPAREN
        | ID LPAREN patternList RPAREN
        | LBRACKET RBRACKET
        | LBRACKET patternList RBRACKET
        ;

patternList : pattern
            | patternList COMMA pattern
            ;

stmtList : stmt
         | stmtList SEMICOLON stmt
         ;

stmt : LET ID ASSIGN expr
     | LBRACE stmtList RBRACE
     | expr
     ;

expr : expr OR expr
     | expr AND expr
     | expr EQ expr
     | expr NEQ expr
     | expr LT expr
     | expr GT expr
     | expr LEQ expr
     | expr GEQ expr
     | expr PLUS expr
     | expr MINUS expr
     | expr MULT expr
     | expr DIV expr
     | INUM
     | RNUM
     | STRING
     | SELF LPAREN RPAREN
     | LPAREN expr RPAREN
     | IF expr THEN expr ELSE expr %prec ELSE
     | MATCH expr LBRACE caseList RBRACE
     | FN LPAREN paramList RPAREN ARROW expr %prec ARROW
     | NOT expr %prec NOT
     | MINUS expr %prec NOT
     | TRY expr CATCH expr %prec CATCH
     | ID
     | ID LPAREN argList RPAREN
     | SEND LPAREN argList RPAREN
     | SPAWN LPAREN argList RPAREN
     | BECOME LPAREN argList RPAREN
     | STOP LPAREN argList RPAREN
     | LBRACKET RBRACKET
     | LBRACKET exprList RBRACKET
     ;

paramList : /* empty */
          | param
          | paramList COMMA param
          ;

param : ID COLON type
      ;

argList : /* empty */
        | exprList
        ;

exprList : expr
         | exprList COMMA expr
         ;

type : ID
      | LPAREN typeList RPAREN
      ;

typeList : type
         | typeList COMMA type
         ;

variantList : variantItem
              | variantList BAR variantItem
              ;

variantItem : ID
              | ID LPAREN typeList RPAREN
              ;

%%