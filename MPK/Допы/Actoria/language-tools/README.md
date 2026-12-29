## Задание 8: Инструменты и сервисы языка

### Цель

Построить языковой сервис (Language Service) для Actoria: семантическую модель, диагностики, подсказки, переход к определению, автодополнение, переименование, и поддержку протоколов LSP и MCP.

### Архитектура

```
SourceText (исходник) → Scanner → Parser → BlockNode (AST)
                                                │
                ┌───────────────────────────────┼───────────────────┐
                ▼                               ▼                   ▼
     SemanticModel                    DiagnosticsProvider    PrettyPrintVisitor
     (области видимости,              (статические правила)   (чтение AST)
      разрешение имён)
                │
                ▼
         LanguageService (ILanguageService)
           ├── GetHover / GetDefinition / GetReferences
           ├── GetCompletion / GetDocumentSymbols
           ├── Rename / GetCodeActions
           └── → LspAdapter / McpAdapter
```

### Tool.cs — точка входа

Абстрактный класс `Tool` с методом `Process(string source)`. Конкретные реализации:

- `PrettyPrintTool` — разбор + PrettyPrintVisitor
- `AnalyzeTool` — разбор + DiagnosticsProvider

### SemanticModel — семантическая модель

Строит иерархию областей видимости (Scope) и таблицу символов:

- `SymbolAt(Position)` — найти символ по позиции
- `References(Symbol)` — собрать все использования символа
- `ScopeAt(Position)` — определить область видимости для позиции
- `VisibleSymbols(Position)` — список видимых имён (для автодополнения)

### DiagnosticsProvider — правила статического анализа

| Код | Уровень | Описание |
|-----|---------|----------|
| `undefined-variable` | Error | Использование необъявленной переменной |
| `unused-variable` | Warning | Переменная объявлена, но не используется |
| `duplicate-declaration` | Error | Два объявления в одной области |
| `assign-never-read` | Info | Присваивание, результат не читается |
| `deep-nesting` | Info | Вложенность блоков > 3 |
| `complex-expression` | Info | Сложность выражения выше порога |
| `magic-number` | Info | Числовой литерал вне let-инициализации |

### LanguageService — реализация ILanguageService

Все методы принимают позицию в исходном тексте и возвращают результат:

| Метод | Назначение |
|-------|------------|
| `GetDiagnostics()` | Все диагностики для программы |
| `GetHover(Position)` | Всплывающая подсказка |
| `GetDefinition(Position)` | Позиция объявления |
| `GetReferences(Position, bool)` | Все использования |
| `GetCompletion(Position)` | Автодополнение |
| `GetDocumentSymbols()` | Список символов верхнего уровня |
| `Rename(Position, string)` | Переименование |
| `GetCodeActions(Range, Diagnostic[])` | Предлагаемые правки |

### Протоколы LSP и MCP

Адаптеры `LspAdapter` и `McpAdapter` оборачивают `ILanguageService` в JSON-RPC:

```csharp
var adapter = new LspAdapter(svc, text);
var resp = adapter.Dispatch("textDocument/hover", request);
```

### Пример

Программа `let a = 1; send(x, a)` должна давать:

- Диагностику `undefined-variable` для `x`
- Hover над `a` → `let a = 1` (объявление)
- Переименование `a` в `z` → 2 правки (объявление + send)

### Сборка и тестирование

```
echo shmester | sudo -S bash templates/tools/build.sh tasks/Actoria/language-tools
echo shmester | sudo -S docker run --rm \
  -v "$PWD/tasks/Actoria/language-tools:/workspace" \
  -w /workspace \
  mcr.microsoft.com/dotnet/sdk:8.0 \
  bash -c 'dotnet TestRunner/bin/Debug/net8.0/TestRunner.dll 2>&1'
```

### Критерии оценки (9 баллов)

| Фикстура | Баллы | Проверяет |
|----------|-------|-----------|
| TestDiagnostics | 2 | undefined-variable, unused-variable, duplicate-declaration |
| TestSemanticModel | 1 | ScopeShadowing, ReferencesCount |
| TestHoverDefinition | 1 | HoverShowsDeclaration, DefinitionJumpsToDecl |
| TestCompletion | 1 | CompletionIncludesVisibleVars |
| TestDocumentSymbols | 1 | ListsVarsAndBlocks |
| TestRename | 1 | RenameVariable, RenameRejectsInvalidName |
| TestCodeActions | 1 | DeclareUndefinedVarFix |
| TestProtocols | 1 | LspInitialize, LspHover, McpListTools, McpCallDiagnostics |