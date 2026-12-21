#include "SearchCommon.hpp"

#include <algorithm>

namespace missionaries::algorithms {

// Контролирует лимит посещённых состояний перед обработкой нового узла.
bool SearchContext::tryVisit() noexcept {
    // Не разрешаем раскрыть следующий узел, когда предел уже достигнут.
    if (visitedNodes >= maxVisitedNodes) {
        // Запоминаем причину остановки для вывода в отчёте.
        limitReached = true;
        return false;
    }
    // Считаем текущий узел и разрешаем алгоритму продолжить его обработку.
    ++visitedNodes;
    return true;
}

// Восстанавливает переходы от старта к цели по сохранённой карте родителей.
std::vector<Move> restorePath(const State& start, const State& target,
                              const ParentMap& parents) {
    // Собираем шаги в обратном порядке, двигаясь от цели к старту.
    std::vector<Move> path;
    // Текущее состояние восстановления начинается с найденной цели.
    State current = target;

    // Поднимаемся по цепочке родителей, пока не вернёмся в начало.
    while (!(current == start)) {
        // Ищем сведения о переходе, которым был найден текущий узел.
        const auto iterator = parents.find(current);
        // Если родителя нет, данные неполны и безопаснее вернуть пустой путь.
        if (iterator == parents.end()) {
            return {};
        }
        // Добавляем сохранённый переход, ведущий в current.
        path.push_back({iterator->second.missionaries, iterator->second.cannibals, current});
        // Продолжаем восстановление от родителя.
        current = iterator->second.parent;
    }

    // Переворачиваем список, чтобы пользователь получил ход от старта к цели.
    std::reverse(path.begin(), path.end());
    // Возвращаем восстановленный маршрут.
    return path;
}

// Копирует число посещённых узлов и причину остановки в ответ алгоритма.
void finishResult(SearchResult& result, const SearchContext& context) noexcept {
    // Переносим накопленный счётчик в результат.
    result.visitedNodes = context.visitedNodes;
    // Сохраняем отметку о достигнутом лимите.
    result.limitReached = context.limitReached;
}

} // namespace missionaries::algorithms

