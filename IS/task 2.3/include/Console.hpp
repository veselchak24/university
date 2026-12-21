#pragma once

#include "Search.hpp"

namespace missionaries::console {

// Показывает название алгоритма, статистику и каждую переправу найденного плана.
void printResult(Algorithm algorithm, const Problem& problem, const State& start,
                 const SearchResult& result);

} // namespace missionaries::console
