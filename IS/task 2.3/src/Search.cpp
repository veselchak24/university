#include "Search.hpp"

#include "SearchCommon.hpp"

namespace missionaries {

// Преобразует enum алгоритма в короткое имя для консольного отчёта.
std::string algorithmName(Algorithm algorithm) {
    // Возвращаем название выбранного метода.
    switch (algorithm) {
    case Algorithm::BFS:
        return "BFS";
    case Algorithm::DFS:
        return "DFS";
    case Algorithm::IDS:
        return "IDS";
    }
    return "?";
}

// Передаёт задачу соответствующей реализации поиска.
SearchResult solve(Algorithm algorithm, const Problem& problem, const State& start) {
    // Выбираем реализацию, сохраняя общий интерфейс запуска.
    switch (algorithm) {
    case Algorithm::BFS:
        return algorithms::bfs(problem, start);
    case Algorithm::DFS:
        return algorithms::dfs(problem, start);
    case Algorithm::IDS:
        return algorithms::ids(problem, start);
    }
    return {};
}

} // namespace missionaries
