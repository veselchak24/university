# Учебные проекты

В этой папке хранятся задания, решения, лекции и конспекты по учебным предметам. Каждый предмет — отдельный каталог со структурой `lectures/`, `conspects/` и `tasks/`. Подробные правила организации и разработки описаны в [AGENTS.md](AGENTS.md).

## Предметы

- [Computer Graphics](Computer%20Graphics/) — лекции и задания по компьютерной графике.
- [IS](IS/) — проекты по информационным системам.
- [MPK](MPK/) — задания по предмету МПК.
- [NLP](NLP/) — лабораторные работы по обработке естественного языка.

Для [NLP/lab4](NLP/lab4/README.md) сохранён согласованный запуск RAG-эксперимента: полный выполненный ноутбук, программно сформированный JSON, оценки и анализ ошибок. Проверка комплекта: `python NLP/lab4/experiment_audit.py`.

Для загрузки больших датасетов установи [Git LFS](https://git-lfs.com/) и выполни `git lfs install`. Файлы `*.parquet` хранятся через Git LFS. Локальные окружения, токены, сборки и результаты обучения исключены из Git.

## Сборка и запуск

У каждой задачи есть свой `CMakeLists.txt`. Конфигурируй её отдельно, указывая в качестве исходного каталога папку задачи и размещая сборку в её подпапке `build/`. Например, для `Computer Graphics/tasks/task 1`:

```powershell
cmake -S "tasks/task 1" -B "tasks/task 1/build"
cmake --build "tasks/task 1/build" --config Release
```

Чтобы собрать только одно задание, укажи его цель. Имя цели совпадает с именем папки задания после замены пробелов на подчёркивания. Например, каталог `tasks/task 1` даёт цель `task_1`:

```powershell
cmake --build "tasks/task 1/build" --config Release --target task_1
```

В Windows запускай программу из каталога сборки конкретного задания, например:

```powershell
& ".\tasks\task 1\build\Release\task_1.exe"
```

Для одноконфигурационных генераторов (например, Ninja или Unix Makefiles) исполняемый файл обычно находится прямо в каталоге сборки задания:

```powershell
./tasks/task\ 1/build/task_1
```

Если проект использует vcpkg, укажи `VCPKG_ROOT` на используемую поставку vcpkg, затем передай его CMake toolchain при конфигурации. Для SDL-проекта используй vcpkg из Visual Studio Build Tools. Manifest `vcpkg.json` хранится рядом с `CMakeLists.txt`; CMake/vcpkg разместят зависимости в build-каталоге задания:

```powershell
$env:VCPKG_ROOT = "путь-к-vcpkg"
cmake -S "tasks/task 1" -B "tasks/task 1/build" -DCMAKE_TOOLCHAIN_FILE="$env:VCPKG_ROOT/scripts/buildsystems/vcpkg.cmake"
cmake --build "tasks/task 1/build" --config Release
```

Например, `Computer Graphics` использует SDL2 и SDL2_ttf из своего `vcpkg.json`. Чтобы собрать и запустить только первое задание, находясь в каталоге предмета:

```powershell
cmake --build "tasks/task 1/build" --config Release --target task_1
& ".\tasks\task 1\build\Release\task_1.exe"
```

При использовании Bash переменную задавай командой `export VCPKG_ROOT="/путь/к/vcpkg"`; остальные команды CMake остаются такими же, а запуск в одноконфигурационной сборке — `./tasks/task\ 1/build/task_1`.

## Как добавить предмет или задание

1. Создай папку предмета и каталоги `lectures/`, `conspects/`, `tasks/` по необходимости.
2. Для каждого задания создай отдельный каталог в `tasks/`, сохрани условие и материалы задания.
3. Для C++ проекта размести точку входа и модули в `src/`, интерфейсы модулей — непосредственно в `include/`. В каждой папке задачи создай отдельный `CMakeLists.txt` и собирай её в `build/` внутри этой же папки.
4. Следуй правилам в [AGENTS.md](AGENTS.md). По умолчанию используется переносимый C++23, если запрос или условие не задаёт иное.

Git-репозиторий здесь не инициализирован.
