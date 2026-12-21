# Продукционная модель диагностики ПК

Один проект C# объединяет прямой и обратный вывод, а также прямой вывод с коэффициентами уверенности. База содержит 50 фактов и 120 правил. Это учебная модель, её рекомендации требуют проверки специалистом.

## Запуск

Нужен .NET 8 SDK. Из папки проекта

~~~powershell
dotnet build ProdModel.csproj
dotnet run --project ProdModel.csproj -- list
dotnet run --project ProdModel.csproj -- forward
dotnet run --project ProdModel.csproj -- backward D01
dotnet run --project ProdModel.csproj -- confidence
dotnet run --project Tests/InferenceTests.csproj -c Release
~~~

В обычных режимах введите, например, `O01,O02,O05`. В режиме confidence можно ввести `O01=0.8,O02=1.0`. Без значения используется коэффициент из базы. Десятичный разделитель — точка. Без аргументов программа предлагает выбрать режим. В backward без аргумента цели программа запросит её ID.

## Файлы

- `Models.cs` содержит общие типы фактов, правил и шагов вывода.
- `KnowledgeBase.cs` читает TSV и проверяет записи и ссылки.
- `InferenceEngine.cs` выполняет вывод и выделяет доказательство цели.
- `ConsoleInterface.cs` читает ввод и печатает объяснения.
- `Program.cs` запускает выбранный режим.
- `data/facts.tsv` и `data/rules.tsv` содержат общую базу.
- `task.md` и `task-confidence.md` сохраняют формулировки двух заданий.

Подробнее о теории и алгоритмах см. [FAQ.md](FAQ.md).
