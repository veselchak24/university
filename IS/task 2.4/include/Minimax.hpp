#pragma once

#include <cstddef>
#include <vector>

// Хранит оценку корневого решения и число рассмотренных узлов дерева.
struct MinimaxResult {
    int score{};
    std::size_t visitedNodes{};
};

// Вычисляет minimax для полного дерева с заданным ветвлением и оценками листьев.
MinimaxResult solveMinimax(int depth, int branchingFactor, const std::vector<int>& leafScores);
