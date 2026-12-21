#pragma once

#include "RiverCrossing.hpp"

#include <cstdint>
#include <string>
#include <vector>

namespace missionaries {

// Выбирает один из трёх способов поиска решения в задаче переправ.
enum class Algorithm { BFS, DFS, IDS };

// Не даёт поиску раскрыть слишком много состояний.
inline constexpr std::uint64_t maxVisitedNodes = 500'000;
// Защищает рекурсивные алгоритмы от чрезмерно длинного пути.
inline constexpr int maxSearchDepth = 1'000;

// Возвращает путь и статистику независимо от выбранного алгоритма.
struct SearchResult {
    bool found{};
    bool guaranteedMinimal{true};
    bool limitReached{};
    std::uint64_t visitedNodes{};
    std::vector<Move> path;
};

// Возвращает короткое имя метода для печати.
std::string algorithmName(Algorithm algorithm);
// Запускает реализацию, соответствующую выбранному алгоритму.
SearchResult solve(Algorithm algorithm, const Problem& problem, const State& start);

} // namespace missionaries
