#include "SearchCommon.hpp"

#include <algorithm>
#include <limits>
#include <utility>

namespace fifteen::algorithms {
namespace {

bool onPath(const State& state, const State& start, const std::vector<PathStep>& path) {
    return state == start || std::any_of(path.begin(), path.end(),
        [&](const PathStep& step) { return step.state == state; });
}

} // namespace

SearchResult depthSearch(const State& start, DepthMode mode) {
    constexpr int found = -1;
    constexpr int infinity = std::numeric_limits<int>::max();
    SearchResult result;
    SearchContext context;
    std::vector<PathStep> path;

    const auto visit = [&](const auto& self, const State& current, int depth, int bound) -> int {
        if (context.shouldStop()) return infinity;
        ++context.visited;

        const int score = depth + (mode == DepthMode::IDAStar ? manhattanDistance(current) : 0);
        if (score > bound) return score;
        if (current == goalState()) return found;
        if (mode == DepthMode::IDS && depth == bound) return depth + 1;

        int nextBound = infinity;
        for (const Move& move : makeMoves(current)) {
            if (onPath(move.state, start, path)) continue;
            path.push_back({move.state, move.direction});
            const int next = self(self, move.state, depth + 1, bound);
            if (next == found) return found;
            path.pop_back();
            if (context.limitReached) return infinity;
            nextBound = std::min(nextBound, next);
        }
        return nextBound;
    };

    int bound = mode == DepthMode::IDAStar ? manhattanDistance(start) : 0;
    while (bound <= maxSearchDepth) {
        const int next = visit(visit, start, 0, bound);
        if (next == found) {
            result.found = true;
            result.path = std::move(path);
            break;
        }
        if (context.limitReached || next == infinity) break;
        bound = next;
    }
    if (!result.found && bound > maxSearchDepth) context.limitReached = true;
    finishResult(result, context);
    return result;
}

SearchResult dfs(const State& start) {
    SearchResult result;
    SearchContext context;
    std::vector<PathStep> path;
    int best = maxSearchDepth + 1;

    const auto visit = [&](const auto& self, const State& current, int depth) -> void {
        if (depth >= best || context.shouldStop()) return;
        ++context.visited;
        if (current == goalState()) {
            best = depth;
            result.path = path;
            return;
        }
        if (depth >= maxSearchDepth) return;

        for (const Move& move : makeMoves(current)) {
            if (onPath(move.state, start, path)) continue;
            path.push_back({move.state, move.direction});
            self(self, move.state, depth + 1);
            path.pop_back();
            if (context.limitReached) return;
        }
    };

    visit(visit, start, 0);
    result.found = !context.limitReached && best <= maxSearchDepth;
    if (!result.found) {
        result.path.clear();
        if (best > maxSearchDepth) context.limitReached = true;
    }
    finishResult(result, context);
    return result;
}
}

