#include "SearchCommon.hpp"

#include <queue>

namespace missionaries::algorithms {

// Ищет кратчайшую последовательность рейсов, обходя безопасные состояния по уровням.
SearchResult bfs(const Problem& problem, const State& start) {
    // Собирает путь и его признаки для возврата в консоль.
    SearchResult result;
    // Считает обработанные состояния и контролирует верхний предел.
    SearchContext context;
    // Не запускает поиск из состояния, нарушающего ограничения задачи.
    if (!isSafeState(start, problem)) {
        return result;
    }

    // Хранит фронтир BFS: состояния извлекаются в порядке числа уже сделанных рейсов.
    std::queue<State> frontier;
    // Запоминает первого родителя для восстановления кратчайшего пути.
    ParentMap parents;
    // Запускаем BFS с исходного состояния.
    frontier.push(start);
    // Помечаем старт, чтобы не добавить его снова при возвратном переходе.
    parents.emplace(start, ParentInfo{start, 0, 0});

    // Обрабатываем очередь, пока остаются достижимые безопасные состояния.
    while (!frontier.empty()) {
        // Берём ближайшее ещё не обработанное состояние.
        const State current = frontier.front();
        // Удаляем его из очереди перед раскрытием.
        frontier.pop();
        // Применяем лимит, учитывая узел до проверки его соседей.
        if (!context.tryVisit()) {
            break;
        }

        // Проверяем цель после извлечения узла, сохраняя кратчайший порядок BFS.
        if (isGoalState(current)) {
            // Помечаем решение найденным и восстанавливаем последовательность рейсов.
            result.found = true;
            result.path = restorePath(start, current, parents);
            finishResult(result, context);
            return result;
        }

        // Генерируем все безопасные рейсы из текущего состояния.
        for (const Move& move : legalMoves(current, problem)) {
            // Если состояние уже имеет родителя, оно уже было поставлено в очередь.
            if (parents.contains(move.state)) {
                continue;
            }
            // Сохраняем текущий узел и рейс как родителя нового состояния.
            parents.emplace(move.state, ParentInfo{current, move.missionaries, move.cannibals});
            // Ставим новое состояние в конец очереди для обхода следующих уровней.
            frontier.push(move.state);
        }
    }

    // Сохраняем статистику даже при недостижимой цели или сработавшем лимите.
    finishResult(result, context);
    // Возвращаем ответ без пути, если цель не была найдена.
    return result;
}

} // namespace missionaries::algorithms

