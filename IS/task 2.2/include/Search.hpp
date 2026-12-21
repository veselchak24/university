#pragma once

#include "Puzzle.hpp"

#include <cstdint>
#include <string>
#include <vector>

namespace fifteen {


enum class Algorithm { BFS, DFS, IDS, AStar, IDAStar };


inline constexpr std::uint64_t maxVisitedNodes = 500'000;

inline constexpr int maxSearchDepth = 80;


struct SearchResult {
    bool found{};
    bool guaranteedMinimal{true};
    bool limitReached{};
    std::vector<PathStep> path;
    std::uint64_t visitedNodes{};
};


std::string algorithmName(Algorithm algorithm);

SearchResult solve(Algorithm algorithm, const State& start);


int manhattanDistance(const State& state) noexcept;

}

