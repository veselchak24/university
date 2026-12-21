#include "SearchCommon.hpp"

#include <unordered_set>

namespace missionaries::algorithms {

SearchResult depthSearch(const Problem& problem, const State& start, bool iterative) {
    SearchResult result;
    result.guaranteedMinimal = iterative;
    if (!isSafeState(start, problem)) return result;

    SearchContext context;
    std::vector<Move> path;
    std::unordered_set<State, StateHash> onPath{start};
    bool cutoff = false;

    const auto visit = [&](const auto& self, const State& current, int depth, int bound) -> bool {
        if (!context.tryVisit()) return false;
        if (isGoalState(current)) return true;

        for (const Move& move : legalMoves(current, problem)) {
            if (!onPath.insert(move.state).second) continue;
            if (depth >= bound) {
                cutoff = true;
                onPath.erase(move.state);
                continue;
            }
            path.push_back(move);
            if (self(self, move.state, depth + 1, bound)) return true;
            path.pop_back();
            onPath.erase(move.state);
            if (context.limitReached) return false;
        }
        return false;
    };

    for (int bound = iterative ? 0 : maxSearchDepth; bound <= maxSearchDepth; ++bound) {
        cutoff = false;
        if (visit(visit, start, 0, bound)) {
            result.found = true;
            result.path = std::move(path);
            break;
        }
        if (context.limitReached || !cutoff || !iterative) break;
    }
    if (!result.found && cutoff) context.limitReached = true;
    finishResult(result, context);
    return result;
}

SearchResult dfs(const Problem& problem, const State& start) {
    return depthSearch(problem, start, false);
}

}
