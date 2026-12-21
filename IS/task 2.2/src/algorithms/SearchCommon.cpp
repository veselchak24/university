#include "SearchCommon.hpp"

#include <algorithm>

namespace fifteen::algorithms {


bool SearchContext::shouldStop() {

    if (visited >= maxVisitedNodes) {

        limitReached = true;
        return true;
    }

    return false;
}


std::vector<PathStep> restorePath(
    State start,
    State target,
    const std::unordered_map<State, ParentInfo>& parents) {

    std::vector<PathStep> path;

    State current = target;

    while (current != start) {

        const auto iterator = parents.find(current);

        if (iterator == parents.end()) {
            return {};
        }

        path.push_back({current, iterator->second.direction});

        current = iterator->second.parent;
    }

    std::reverse(path.begin(), path.end());

    return path;
}


void finishResult(SearchResult& result, const SearchContext& context) {

    result.visitedNodes = context.visited;

    result.limitReached = context.limitReached;
}

}

