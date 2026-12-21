#include "SearchInternal.hpp"

#include <queue>
#include <unordered_set>

namespace state_search {
namespace {

SearchResult search(int start, int target, const std::vector<Operation>& operations,
                    SearchBounds bounds, bool reverse) {
    using namespace detail;
    const auto begin = Clock::now();
    const std::string method = reverse ? "Обратный BFS" : "Прямой BFS";
    if (start == target) return finish(method, 0, 1, begin);
    const int root = reverse ? target : start;
    const int goal = reverse ? start : target;
    std::queue<int> queue;
    std::unordered_set<int> visited{root};
    queue.push(root);
    int length = 0;

    while (!queue.empty()) {
        const auto count = queue.size();
        ++length;
        for (std::size_t i = 0; i < count; ++i) {
            const int current = queue.front();
            queue.pop();
            for (Operation operation : operations) {
                const auto next = nextValue(current, operation, reverse);
                if (!next || !inBounds(*next, bounds) || !visited.insert(*next).second) continue;
                if (*next == goal) return finish(method, length, static_cast<int>(visited.size()), begin);
                queue.push(*next);
            }
        }
    }
    return finish(method, -1, static_cast<int>(visited.size()), begin,
                  "Решение не найдено в выбранном диапазоне.");
}

}

SearchResult breadthFirstSearch(int start, int target,
    const std::vector<Operation>& operations, SearchBounds bounds) {
    return search(start, target, operations, bounds, false);
}

SearchResult reverseBreadthFirstSearch(int start, int target,
    const std::vector<Operation>& operations, SearchBounds bounds) {
    return search(start, target, operations, bounds, true);
}

}
