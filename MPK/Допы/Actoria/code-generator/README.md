## Задание 7: Генерация и исполнение кода

### Цель

Реализовать интерпретатор языка Actoria с помощью генерации IL-кода через `System.Reflection.Emit.DynamicMethod`. AST обходится визитором `GenCodeVisitor`, который конструирует динамический метод и выполняет его.

### Модель исполнения

Программа на Actoria транслируется в команды динамического метода:

1. **let** — объявляет локальную переменную и загружает значение
2. **send(target, msg)** — печатает msg в стандартный вывод (имитация отправки)
3. **Арифметика** — компилируется в CIL-команды `Add`, `Sub`, `Mul`, `Div`
4. **Вызовы** — выражения вычисляются слева направо

### GenCodeVisitor

Процессор AST, наследующий `Visitor`. Для каждого типа узла генерирует соответствующие IL-команды:

```csharp
public override void VisitIntNumNode(IntNumNode num)
{
    genc.Emit(OpCodes.Ldc_I4, num.Num);   // загрузить константу
}

public override void VisitLetNode(LetNode n)
{
    n.Expr.Visit(this);                       // вычислить выражение
    if (!vars.ContainsKey(n.Name))
        vars[n.Name] = genc.DeclareLocal(typeof(int));
    genc.Emit(OpCodes.Stloc, vars[n.Name]);  // сохранить в переменную
}

public override void VisitSendNode(SendNode n)
{
    n.Msg.Visit(this);                        // загрузить сообщение
    genc.EmitWriteLine();                     // Console.WriteLine
}

public override void VisitBinOpNode(BinOpNode binop)
{
    binop.Left.Visit(this);
    binop.Right.Visit(this);
    switch (binop.Op) {
        case "+": genc.Emit(OpCodes.Add); break;
        case "-": genc.Emit(OpCodes.Sub); break;
        case "*": genc.Emit(OpCodes.Mul); break;
        case "/": genc.Emit(OpCodes.Div); break;
    }
}
```

### GenCodeCreator

Обёртка над `ILGenerator`, предоставляющая методы `Emit`, `DeclareLocal`, `DefineLabel`, `MarkLabel`. Ведёт список текстовых команд для отладки.

### Пример: трассировка команд

Программа:
```
let x = 5; send(y, x)
```

Порождает команды:
```
Ldc_I4 5
DeclareLocal var0: System.Int32
Stloc var0
Ldloc var0
WriteLine
Ret
```

### Пример: вывод программы

```
send(x, 42)         → stdout: 42
send(x, 3 + 4)      → stdout: 7
let x = 5; send(y, x) → stdout: 5
```

### Сборка и тестирование

```
echo shmester | sudo -S bash templates/tools/build.sh tasks/Actoria/code-generator
echo shmester | sudo -S docker run --rm \
  -v "$PWD/tasks/Actoria/code-generator:/workspace" \
  -w /workspace \
  mcr.microsoft.com/dotnet/sdk:8.0 \
  bash -c 'dotnet TestRunner/bin/Debug/net8.0/TestRunner.dll 2>&1'
```

### Критерии оценки (7 баллов)

| Тест | Баллы | Проверяет |
|------|-------|-----------|
| TestSendOutput | 1.75 | send печатает число |
| TestLetSend | 1.75 | let + send (переменная) |
| TestExpression | 1.75 | Арифметическое выражение |
| TestComplexExpr | 1.75 | Составное выражение |