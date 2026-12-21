#pragma once

#include "Search.hpp"

#include <unordered_map>

namespace fifteen::algorithms {


struct SearchContext {

    std::uint64_t visited{};

    bool limitReached{};


    bool shouldStop();
};


struct ParentInfo {
    State parent;
    MoveDirection direction{};
};


std::vector<PathStep> restorePath(
    State start,
    State target,
    const std::unordered_map<State, ParentInfo>& parents);


void finishResult(SearchResult& result, const SearchContext& context);


SearchResult bfs(const State& start);

SearchResult dfs(const State& start);
enum class DepthMode { IDS, IDAStar };
SearchResult depthSearch(const State& start, DepthMode mode);

SearchResult ids(const State& start);

SearchResult aStar(const State& start);

SearchResult idaStar(const State& start);

}



