#include "Minimax.hpp"

#include <algorithm>
#include <limits>
#include <stdexcept>

namespace {
int evaluate(int level, std::size_t firstLeaf, int depth, int branchingFactor,
             const std::vector<int>& scores, int alpha, int beta, std::size_t& visited) {
    ++visited;
    if (level == depth) {
        return scores[firstLeaf];
    }

    const std::size_t childSpan = [&] {
        std::size_t span = 1;
        for (int i = level + 1; i < depth; ++i) {
            span *= static_cast<std::size_t>(branchingFactor);
        }
        return span;
    }();

    const bool maximizing = (level % 2 == 0);
    int best = maximizing ? std::numeric_limits<int>::min() : std::numeric_limits<int>::max();
    for (int child = 0; child < branchingFactor; ++child) {
        const auto childIndex = firstLeaf + static_cast<std::size_t>(child) * childSpan;
        const int value = evaluate(level + 1, childIndex, depth, branchingFactor,
                                   scores, alpha, beta, visited);
        if (maximizing) {
            best = std::max(best, value);
            alpha = std::max(alpha, best);
        } else {
            best = std::min(best, value);
            beta = std::min(beta, best);
        }
        if (alpha >= beta) {
            break;
        }
    }
    return best;
}
}

MinimaxResult solveMinimax(int depth, int branchingFactor, const std::vector<int>& leafScores) {
    if (depth <= 0 || branchingFactor <= 0) {
        throw std::invalid_argument("Глубина и ветвление должны быть положительными.");
    }
    std::size_t expected = 1;
    for (int i = 0; i < depth; ++i) {
        expected *= static_cast<std::size_t>(branchingFactor);
    }
    if (leafScores.size() != expected) {
        throw std::invalid_argument("Количество оценок листьев не равно B^D.");
    }

    MinimaxResult result;
    result.score = evaluate(0, 0, depth, branchingFactor, leafScores,
                            std::numeric_limits<int>::min(),
                            std::numeric_limits<int>::max(), result.visitedNodes);
    return result;
}
