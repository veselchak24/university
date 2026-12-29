%{
    public BlockNode root;
    public Parser(AbstractScanner<ValueType, LexLocation> scanner) : base(scanner) { }
%}

%output = SimpleYacc.cs

%union {
    public int iVal;
    public double dVal;
    public string sVal;
    public Node nVal;
    public ExprNode eVal;
    public StatementNode stVal;
    public BlockNode blVal;
    public List<ExprNode> elVal;
    public List<StatementNode> slVal;
    public List<CaseNode> clVal;
}

%using ProgramTree;
%namespace SimpleParser

%token ACTOR RECEIVE CASE SEND SPAWN SELF BECOME STOP
%token MODULE IMPORT EXPORT SUPERVISE STRATEGY CHILD RESTART
%token TRY CATCH FN LET IF THEN ELSE TYPE MATCH
%token AND OR NOT
%token ARROW ARROW2 ASSIGN BAR COLONCOLON
%token LPAREN RPAREN LBRACE RBRACE LBRACKET RBRACKET
%token COMMA SEMICOLON COLON
%token PLUS MINUS MULT DIV EQ NEQ LT GT LEQ GEQ
%token <iVal> INUM
%token <dVal> RNUM
%token <sVal> ID STRING

%left OR
%left AND
%nonassoc EQ NEQ LT GT LEQ GEQ
%left PLUS MINUS
%left MULT DIV
%right NOT

%type <blVal> program
%type <eVal> expr
%type <stVal> stmt
%type <slVal> stmtList
%type <elVal> argList exprList
%type <clVal> caseList
%type <stVal> actorDecl
%type <sVal> pattern nameList

%start program
%%

program : stmtList { root = new BlockNode(new EmptyNode()); root.StList = $1; $$ = root; }
        ;

stmtList : actorDecl { $$ = new List<StatementNode>(); $$.Add($1); }
         | stmt { $$ = new List<StatementNode>(); $$.Add($1); }
         | stmtList SEMICOLON stmt { $1.Add($3); $$ = $1; }
         | stmtList SEMICOLON actorDecl { $1.Add($3); $$ = $1; }
         | stmtList actorDecl { $1.Add($2); $$ = $1; }
         ;

stmt : LBRACE stmtList RBRACE { var b = new BlockNode(new EmptyNode()); b.StList = $2; $$ = b; }
     | LBRACE RBRACE { var b = new BlockNode(new EmptyNode()); b.StList.Clear(); $$ = b; }
     | SEND LPAREN expr COMMA expr RPAREN { $$ = new SendNode($3, $5); }
     | SPAWN LPAREN expr RPAREN { $$ = new SpawnNode($3); }
     | BECOME LPAREN expr RPAREN { $$ = new BecomeNode($3); }
     | STOP LPAREN expr RPAREN { $$ = new StopNode($3); }
     | LET ID ASSIGN expr { $$ = new LetNode($2, $4); }
     | expr { $$ = new ExprStatementNode($1); }
     ;

actorDecl : ACTOR ID LBRACE RECEIVE LBRACE caseList RBRACE RBRACE
            { $$ = new ActorNode($2, $6); }
          ;
caseList : /* empty */ { $$ = new List<CaseNode>(); }
         | caseList CASE pattern ARROW stmtList { $1.Add(new CaseNode($3, $5)); $$ = $1; }
         ;
pattern : ID { $$ = $1; }
        | ID LPAREN RPAREN { $$ = $1 + "()"; }
        | ID LPAREN nameList RPAREN { $$ = $1 + "(" + $3 + ")"; }
        ;
nameList : ID { $$ = $1; }
         | nameList COMMA ID { $$ = $1 + ", " + $3; }
         ;

expr : expr OR expr { $$ = new BinOpNode($1, $3, "or"); }
     | expr AND expr { $$ = new BinOpNode($1, $3, "and"); }
     | expr EQ expr { $$ = new BinOpNode($1, $3, "=="); }
     | expr NEQ expr { $$ = new BinOpNode($1, $3, "!="); }
     | expr LT expr { $$ = new BinOpNode($1, $3, "<"); }
     | expr GT expr { $$ = new BinOpNode($1, $3, ">"); }
     | expr LEQ expr { $$ = new BinOpNode($1, $3, "<="); }
     | expr GEQ expr { $$ = new BinOpNode($1, $3, ">="); }
     | expr PLUS expr { $$ = new BinOpNode($1, $3, "+"); }
     | expr MINUS expr { $$ = new BinOpNode($1, $3, "-"); }
     | expr MULT expr { $$ = new BinOpNode($1, $3, "*"); }
     | expr DIV expr { $$ = new BinOpNode($1, $3, "/"); }
     | INUM { $$ = new IntNumNode($1); }
     | STRING { $$ = new StringNode($1); }
     | ID { $$ = new IdNode($1); }
     | ID LPAREN argList RPAREN { $$ = new CallNode($1, $3); }
     | SELF LPAREN RPAREN { $$ = new SelfNode(); }
     | LPAREN expr RPAREN { $$ = $2; }
     ;

argList : /* empty */ { $$ = new List<ExprNode>(); }
        | exprList { $$ = $1; }
        ;

exprList : expr { $$ = new List<ExprNode>(); $$.Add($1); }
         | exprList COMMA expr { $1.Add($3); $$ = $1; }
         ;

%%