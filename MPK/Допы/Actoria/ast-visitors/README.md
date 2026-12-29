## Задание 6: Посетители синтаксического дерева

### Цель

Реализовать паттерн Visitor для обхода AST языка Actoria и написать набор визиторов для анализа программ.

### Базовый класс Visitor

Абстрактный класс `Visitor` объявляет виртуальные методы `Visit*` для каждого типа узла AST:

```csharp
public abstract class Visitor
{
    public virtual void VisitIdNode(IdNode id) { }
    public virtual void VisitIntNumNode(IntNumNode num) { }
    public virtual void VisitBinOpNode(BinOpNode binop) { }
    public virtual void VisitBlockNode(BlockNode bl) { }
    public virtual void VisitSendNode(SendNode n) { }
    public virtual void VisitSpawnNode(SpawnNode n) { }
    public virtual void VisitBecomeNode(BecomeNode n) { }
    public virtual void VisitStopNode(StopNode n) { }
    public virtual void VisitLetNode(LetNode n) { }
    public virtual void VisitCallNode(CallNode n) { }
    public virtual void VisitSelfNode(SelfNode n) { }
    public virtual void VisitStringNode(StringNode n) { }
    public virtual void VisitEmptyNode(EmptyNode n) { }
    public virtual void VisitExprStatementNode(ExprStatementNode n) { }
}
```

### AutoVisitor — автоматический обход

`AutoVisitor` наследует `Visitor` и переопределяет каждый метод так, чтобы он рекурсивно обходил дочерние узлы. Конкретные визиторы наследуют `AutoVisitor` и переопределяют только нужные методы.

### PrettyPrintVisitor — восстановление текста программы

Принимает AST, строит строковое представление с отступами:

```
send(Counter, inc)
let x = 42
{
  become(counting)
  spawn(Logger)
}
```

Формат вывода:
- Операторы на отдельных строках с отступом 2 пробела
- Блоки `{ ... }` с увеличением отступа
- Выражения заключаются в скобки для явной группировки

### Конкретные визиторы

| Визитор | Описание |
|---------|----------|
| `SendCountVisitor` | Подсчитывает количество вызовов `send()` |
| `CallCountVisitor` | Подсчитывает количество вызовов каждой функции |
| `NestingVisitor` | Определяет максимальную глубину вложенности блоков |
| `ActorCountVisitor` | Подсчитывает количество объявлений актёров |
| `MessageFlowVisitor` | Собирает пары (отправитель, сообщение) — граф потока сообщений |
| `PrettyPrintVisitor` | Восстанавливает исходный текст программы |

### Пример работы

```csharp
Parser p = Parse("send(a, 1); send(b, 2)");
var v = new SendCountVisitor();
p.root.Visit(v);
Console.WriteLine(v.Count); // 2
```

### Пример программы для тестирования

```
actor Counter {
  receive {
    case inc => become(counting)
    case get(sender) => send(sender, 0)
  }
}

actor Main {
  receive {
    case start => send(Counter, inc)
  }
}
```

Вывод `ActorCountVisitor`: 2
Вывод `MessageFlowVisitor`: [Main -> Counter: inc]

### Сборка и тестирование

```
echo shmester | sudo -S bash templates/tools/build.sh tasks/Actoria/ast-visitors
echo shmester | sudo -S docker run --rm \
  -v "$PWD/tasks/Actoria/ast-visitors:/workspace" \
  -w /workspace \
  mcr.microsoft.com/dotnet/sdk:8.0 \
  bash -c 'dotnet TestRunner/bin/Debug/net8.0/TestRunner.dll 2>&1'
```

### Критерии оценки (6 баллов)

| Тест | Баллы | Проверяет |
|------|-------|-----------|
| TestSendCount | 1.0 | SendCountVisitor считает send |
| TestNesting | 1.0 | NestingVisitor находит глубину |
| TestCallCount | 1.0 | CallCountVisitor подсчитывает вызовы |
| TestPrettyPrint | 1.5 | PrettyPrintVisitor печатает send |
| TestMessageFlow | 1.5 | MessageFlowVisitor собирает потоки |