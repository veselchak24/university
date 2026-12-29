## Задание 4: Синтаксический анализатор (GPPG)

### Цель

Разработать LALR(1)-грамматику языка Actoria в формате GPPG и реализовать парсер, проверяющий синтаксическую корректность программ.

### Грамматика языка Actoria

Программа состоит из последовательных объявлений верхнего уровня:

```
program -> topLevel
topLevel -> topLevel topItem | ε
topItem  -> module | declaration
declaration -> actorDecl | fnDecl | typeDecl | superviseDecl
```

**Модули:** группируют объявления с импортом и экспортом:

```
module -> module ID { moduleBody }
moduleBody -> moduleBody importStmt | moduleBody exportStmt | moduleBody declaration | ε
importStmt -> import ID
exportStmt -> export ID
```

**Актёры:** основная единица, содержит блок `receive` с вариантами `case`:

```
actorDecl -> actor ID { receive { caseList } }
caseList -> caseList case pattern => stmtList | ε
pattern   -> ID | ID ( patternList ) | [] | [ patternList ]
```

**Функции и типы:**

```
fnDecl  -> fn ID ( paramList ) : ID = expr
typeDecl -> type ID = variantList
variantList -> variantItem | variantList | variantItem
variantItem -> ID | ID ( typeList )
```

**Супервизор:** стратегия перезапуска и дочерние процессы:

```
superviseDecl -> supervise ID { strategy childList }
strategy -> strategy ID
childList -> childList child ID { restart ID } | ε
```

**Выражения** поддерживают арифметику, сравнение, логику, вызовы и конструкции языка:

```
expr -> expr OR expr | expr AND expr | expr EQ expr | expr NEQ expr
      | expr LT expr | expr GT expr | expr LEQ expr | expr GEQ expr
      | expr PLUS expr | expr MINUS expr | expr MULT expr | expr DIV expr
      | INUM | RNUM | STRING | ID | self()
      | ( expr ) | if expr then expr else expr
      | match expr { caseList }
      | fn ( paramList ) => expr
      | not expr | - expr
      | ID ( argList ) | send( argList ) | spawn( argList )
      | become( argList ) | stop( argList )
      | [] | [ exprList ]
```

### Таблица токенов

| Токен | Лексема | Описание |
|-------|---------|----------|
| ACTOR | `actor` | Объявление актёра |
| RECEIVE | `receive` | Блок приёма сообщений |
| CASE | `case` | Вариант в `receive` или `match` |
| SEND | `send` | Отправить сообщение |
| SPAWN | `spawn` | Создать актёра |
| SELF | `self` | Ссылка на текущего актёра |
| BECOME | `become` | Смена поведения |
| STOP | `stop` | Остановка актёра |
| MODULE/IMPORT/EXPORT | `module`/`import`/`export` | Модульная система |
| SUPERVISE/STRATEGY/CHILD/RESTART | `supervise`/etc. | Супервизор |
| TRY/CATCH | `try`/`catch` | Обработка ошибок |
| FN/LET | `fn`/`let` | Функции и привязки |
| IF/THEN/ELSE | `if`/`then`/`else` | Условное выражение |
| TYPE/MATCH | `type`/`match` | Типы и сопоставление |
| AND/OR/NOT | `and`/`or`/`not` | Логические операторы |
| ARROW | `=>` | Стрелка в `case`/`fn` |
| ARROW2 | `->` | Стрелка возврата |
| ASSIGN | `=` | Присваивание |
| COLONCOLON | `::` | Конструктор списка |
| BAR | `|` | Разделитель вариантов |
| PLUS/MINUS/MULT/DIV | `+` `-` `*` `/` | Арифметика |
| EQ/NEQ/LT/GT/LEQ/GEQ | `==` `!=` `<` `>` `<=` `>=` | Сравнение |
| INUM/RNUM/STRING/ID | числа, строки, имена | Литералы |

### Приоритеты и ассоциативность

```
%left OR
%left AND
%nonassoc EQ NEQ LT GT LEQ GEQ
%left PLUS MINUS
%left MULT DIV
%right NOT
```

### Пример программы

```
actor Counter {
  receive {
    case inc => become(counting)
    case get(sender) => send(sender, 0)
  }
}

actor Main {
  receive {
    case start => spawn(Counter)
  }
}
```

### Сборка и тестирование

```
echo shmester | sudo -S bash templates/tools/build.sh tasks/Actoria/generated-parser
echo shmester | sudo -S docker run --rm \
  -v "$PWD/tasks/Actoria/generated-parser:/workspace" \
  -w /workspace \
  mcr.microsoft.com/dotnet/sdk:8.0 \
  bash -c 'dotnet TestRunner/bin/Debug/net8.0/TestRunner.dll 2>&1'
```

### Критерии оценки (8 баллов)

| Тест | Баллы | Проверяет |
|------|-------|-----------|
| TestActorDefinition | 1.6 | Разбор объявления актёра |
| TestModule | 1.6 | Разбор модуля с экспортом |
| TestSupervise | 1.6 | Разбор супервизора |
| TestExpressions | 1.6 | Арифметические операции |
| TestFullProgram | 1.6 | Полная программа |