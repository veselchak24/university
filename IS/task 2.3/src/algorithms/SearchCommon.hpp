#pragma once

#include "Search.hpp"

#include <unordered_map>

namespace missionaries::algorithms {

// Общие счётчики и флаг для контроля лимита узлов у всех поисков.
struct SearchContext {
    // Сколько состояний алгоритм действительно раскрыл.
    std::uint64_t visitedNodes{};
    // Показывает, что был достигнут максимальный допустимый объём поиска.
    bool limitReached{};

    // Увеличивает счётчик, если лимит ещё не достигнут; иначе запрещает обработку узла.
    bool tryVisit() noexcept;
};

// Хранит состояние-предка и переход, которым получено дочернее состояние.
struct ParentInfo {
    State parent;
    int missionaries;
    int cannibals;
};

// Хеш-таблица родителей позволяет быстро искать уже посещённые состояния.
using ParentMap = std::unordered_map<State, ParentInfo, StateHash>;

// Восстанавливает маршрут от начального состояния к найденному целевому.
std::vector<Move> restorePath(const State& start, const State& target,
                              const ParentMap& parents);

// Копирует статистику контекста в возвращаемый результат.
void finishResult(SearchResult& result, const SearchContext& context) noexcept;

// Находит кратчайшее решение обходом в ширину.
SearchResult bfs(const Problem& problem, const State& start);
// Обходит одну ветку до глубины, но не гарантирует кратчайшее решение.
SearchResult depthSearch(const Problem& problem, const State& start, bool iterative);
SearchResult dfs(const Problem& problem, const State& start);
// Повторяет поиск в глубину с растущей границей и ищет минимальное число рейсов.
SearchResult ids(const Problem& problem, const State& start);

} // namespace missionaries::algorithms

