## Задание 3. Парсер рекурсивного спуска для языка Actoria

Создать ручной парсер методом рекурсивного спуска для языка **Actoria** (версия 0.3).

Версия 0.3 поддерживает всё из 0.1–0.2, а также:

- Определения модулей: `module Имя { export ... actor ... }`
- Супервизор: `supervise Имя { strategy ... child ... }`
- Выражения: арифметические, сравнения, логические
- Вложенные комментарии `{- -}` и строчные `--`

### Грамматика (рекурсивный спуск)

```
program     : topLevel*
topLevel    : module | supervise | actorDecl
actorDecl   : ACTOR ID LBRACE receiveBlock RBRACE
receiveBlock: RECEIVE LBRACE caseList RBRACE
caseList    : caseDef*
caseDef     : CASE pattern ARROW action
pattern     : ID ( params? )
params      : ID ( COMMA ID )*
action      : sendAction | becomeAction | spawnAction | stopAction | ifAction | action ( COMMA action )*
sendAction  : SEND LPAREN expr COMMA expr RPAREN
becomeAction: BECOME LPAREN expr RPAREN
spawnAction : SPAWN LPAREN expr RPAREN
stopAction  : STOP
ifAction    : IF expr THEN action ( ELSE action )?
expr        : orExpr
orExpr      : andExpr ( OR andExpr )*
andExpr     : cmpExpr ( AND cmpExpr )*
cmpExpr     : addExpr ( ( EQ | NEQ | LT | GT | LEQ | GEQ ) addExpr )*
addExpr     : mulExpr ( ( PLUS | MINUS ) mulExpr )*
mulExpr     : unaryExpr ( ( MULT | DIV ) unaryExpr )*
unaryExpr   : NOT unaryExpr | MINUS unaryExpr | primary
primary     : INUM | ID | LPAREN expr RPAREN
```

### Ключевые слова

`actor`, `receive`, `case`, `send`, `spawn`, `self`, `become`, `stop`,
`module`, `import`, `export`, `supervise`, `strategy`, `child`, `restart`,
`try`, `catch`, `fn`, `let`, `if`, `then`, `else`, `and`, `or`, `not`,
`type`, `match`

### Необходимо реализовать

Класс `Parser` в `Task/Task.cs`:

- `Progr()` — точка входа: разбор `topLevel*` до `EOF`
- `Statement()`, `Expr()` — разбор конструкций и выражений
- Методы для каждой нетерминальной грамматической конструкции
- `SyntaxError()` с указанием строки и столбца

Методы должны выбрасывать `ParserException` при синтаксической ошибке.

### Зависимости

`Dependency/Lexer.cs` — полный лексер для Actoria 0.3
(ключевые слова, числа, строки, операторы, комментарии).

### Пример

Входная программа:
```
actor Calc {
  receive {
    case compute(x, s) => send(s, x + 1)
    case test(a, b) => if a > b then send(self(), a) else send(self(), b)
  }
}
```

Парсер должен разобрать программу без ошибок. При наличии синтаксической
ошибки (пропущенная скобка, неизвестная конструкция) должно быть выброшено
исключение `ParserException` с указанием строки и столбца.

### Сборка

```
bash templates/tools/build.sh tasks/Actoria/descent-parser
```