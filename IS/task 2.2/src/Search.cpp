#include "Search.hpp"

#include "algorithms/SearchCommon.hpp"

namespace fifteen {


std::string algorithmName(Algorithm algorithm) {

    switch (algorithm) {
    case Algorithm::BFS:
        return "BFS";
    case Algorithm::DFS:
        return "DFS";
    case Algorithm::IDS:
        return "IDS";
    case Algorithm::AStar:
        return "A*";
    case Algorithm::IDAStar:
        return "IDA*";
    }
    return "?";
}


SearchResult solve(Algorithm algorithm, const State& start) {

    switch (algorithm) {
    case Algorithm::BFS:
        return algorithms::bfs(start);
    case Algorithm::DFS:
        return algorithms::dfs(start);
    case Algorithm::IDS:
        return algorithms::ids(start);
    case Algorithm::AStar:
        return algorithms::aStar(start);
    case Algorithm::IDAStar:
        return algorithms::idaStar(start);
    }
    return {};
}

}

