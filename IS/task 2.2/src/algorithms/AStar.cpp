#include "SearchCommon.hpp"

#include <queue>
#include <unordered_map>

namespace fifteen::algorithms {


SearchResult aStar(const State& start) {
    SearchResult result;
    SearchContext context;

    struct QueueNode {
        State state;
        int g{};
        int h{};
    };

    struct Compare {
        bool operator()(const QueueNode& left, const QueueNode& right) const {
            return left.g + left.h > right.g + right.h;
        }
    };

    std::priority_queue<QueueNode, std::vector<QueueNode>, Compare> frontier;
    std::unordered_map<State, int> bestG;
    std::unordered_map<State, ParentInfo> parents;

    bestG.reserve(50'000);
    parents.reserve(50'000);

    frontier.push({start, 0, manhattanDistance(start)});
    bestG.emplace(start, 0);
    parents.emplace(start, ParentInfo{});

    while (!frontier.empty()) {
        if (context.shouldStop()) {
            break;
        }
        const QueueNode node = frontier.top();
        frontier.pop();

        const auto best = bestG.find(node.state);
        if (best == bestG.end() || best->second != node.g) {
            continue;
        }

        ++context.visited;

        if (node.state == goalState()) {
            result.found = true;
            result.path = restorePath(start, node.state, parents);
            finishResult(result, context);
            return result;
        }

        for (const Move& move : makeMoves(node.state)) {
            const int candidateG = node.g + 1;
            const auto existing = bestG.find(move.state);

            if (existing != bestG.end() && existing->second <= candidateG) {
                continue;
            }

            bestG[move.state] = candidateG;
            parents[move.state] = ParentInfo{node.state, move.direction};

            frontier.push({move.state, candidateG, manhattanDistance(move.state)});
        }
    }

    finishResult(result, context);
    return result;
}

}

