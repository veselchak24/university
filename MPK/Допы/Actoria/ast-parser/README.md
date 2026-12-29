## Задание 5: Построение синтаксического дерева (AST)

### Цель

Дополнить GPPG-парсер семантическими действиями, строящими абстрактное синтаксическое дерево (AST) программы на языке Actoria.

### Иерархия узлов AST (ProgramTree.cs)

Корневой узел — `BlockNode`, содержащий список `StatementNode`. Все узлы наследуют пустому классу `Node` (с Visit-методом в задании 6).

```
Node
├── ExprNode
│   ├── IdNode          — идентификатор
│   ├── IntNumNode       — целое число
│   ├── StringNode        — строка
│   ├── SelfNode          — self()
│   ├── BinOpNode         — бинарная операция (Left, Right, Op)
│   └── CallNode          — вызов (Name, Args)
└── StatementNode
    ├── BlockNode         — блок { stmtList }
    ├── SendNode          — send(Target, Msg)
    ├── SpawnNode         — spawn(ActorRef)
    ├── BecomeNode        — become(NewBehaviour)
    ├── StopNode          — stop(Reason)
    ├── LetNode           — let Name = Expr
    ├── EmptyNode         — пустой оператор
    └── ExprStatementNode — выражение как оператор
```

### Семантические действия в .y

Каждое правило грамматики содержит C#-действие, создающее узел AST:

```yacc
stmtList : stmt              { $$ = new BlockNode($1); }
         | stmtList SEMICOLON stmt  { $$ = $1; $1.Add($3); }
         ;

stmt : LET ID ASSIGN expr    { $$ = new LetNode($2, $4); }
     | LBRACE stmtList RBRACE { $$ = $2; }
     | expr                   { $$ = new ExprStatementNode($1); }
     ;

expr : SEND LPAREN argList RPAREN    { $$ = new CallNode("send", $3); }
     | SPAWN LPAREN argList RPAREN   { $$ = new CallNode("spawn", $3); }
     | BECOME LPAREN argList RPAREN  { $$ = new CallNode("become", $3); }
     | STOP LPAREN argList RPAREN    { $$ = new CallNode("stop", $3); }
     | expr PLUS expr                { $$ = new BinOpNode($1, $3, "+"); }
     | expr MINUS expr               { $$ = new BinOpNode($1, $3, "-"); }
     | expr MULT expr                { $$ = new BinOpNode($1, $3, "*"); }
     | expr DIV expr                 { $$ = new BinOpNode($1, $3, "/"); }
     | INUM                          { $$ = new IntNumNode($1.iVal); }
     | ID                            { $$ = new IdNode($1.sVal); }
     | ID LPAREN argList RPAREN      { $$ = new CallNode($1.sVal, $3); }
     | SELF LPAREN RPAREN            { $$ = new SelfNode(); }
     ;
```

Для передачи семантических значений используется `%union`:

```
%union { int iVal; double dVal; string sVal; ProgramTree.Node* nVal; }
%token <iVal> INUM
%token <sVal> ID STRING
%type <nVal> expr stmt stmtList argList
```

### Пример: JSON-вывод AST

Программа `send(Counter, inc)` порождает JSON:

```json
{
  "$type": "ProgramTree.BlockNode, SimpleLang",
  "StList": {
    "$values": [{
      "$type": "ProgramTree.SendNode, SimpleLang",
      "Target": { "$type": "ProgramTree.IdNode, SimpleLang", "Name": "Counter" },
      "Msg": { "$type": "ProgramTree.IdNode, SimpleLang", "Name": "inc" }
    }]
  }
}
```

### Пример программы

```
actor Logger {
  receive {
    case log(msg) => let x = 42; send(self(), x + 1)
  }
}
```

### Сборка и тестирование

```
echo shmester | sudo -S bash templates/tools/build.sh tasks/Actoria/ast-parser
echo shmester | sudo -S docker run --rm \
  -v "$PWD/tasks/Actoria/ast-parser:/workspace" \
  -w /workspace \
  mcr.microsoft.com/dotnet/sdk:8.0 \
  bash -c 'dotnet TestRunner/bin/Debug/net8.0/TestRunner.dll 2>&1'
```

### Критерии оценки (8 баллов)

| Тест | Баллы | Проверяет |
|------|-------|-----------|
| TestSendStatement | 1.6 | Построение SendNode |
| TestLetStatement | 1.6 | Построение LetNode с именем |
| TestSpawnStatement | 1.6 | Построение SpawnNode |
| TestBecomeStatement | 1.6 | Построение BecomeNode |
| TestExpression | 1.6 | Построение BinOpNode |