#include "SearchCommon.hpp"

#include <queue>
#include <unordered_map>

namespace fifteen::algorithms {


SearchResult bfs(const State& start) {
    SearchResult result;
    SearchContext context;

    if (start == goalState()) {
        result.found = true;
        finishResult(result, context);
        return result;
    }

    std::queue<State> frontier;
    std::unordered_map<State, ParentInfo> parents;

    parents.reserve(50'000);
    frontier.push(start);
    parents.emplace(start, ParentInfo{});

    while (!frontier.empty()) {
        if (context.shouldStop()) {
            break;
        }
        const State current = frontier.front();
        frontier.pop();

        ++context.visited;

        for (const Move& move : makeMoves(current)) {
            if (parents.contains(move.state)) {
                continue;
            }

            parents.emplace(move.state, ParentInfo{current, move.direction});

            if (move.state == goalState()) {

                result.found = true;
                result.path = restorePath(start, move.state, parents);
                finishResult(result, context);
                return result;
            }

            frontier.push(move.state);
        }
    }


    finishResult(result, context);

    return result;
}

}

