#pragma once

#include <cstddef>
#include <vector>

struct MinimaxResult {
    int score{};
    std::size_t visitedNodes{};
};

MinimaxResult solveMinimax(int depth, int branchingFactor, const std::vector<int>& leafScores);
