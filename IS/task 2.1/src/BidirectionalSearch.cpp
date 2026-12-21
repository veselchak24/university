#include "SearchInternal.hpp"

#include <algorithm>
#include <limits>
#include <queue>
#include <unordered_map>

namespace state_search {

SearchResult bidirectionalBreadthFirstSearch(int start, int target,
    const std::vector<Operation>& operations, SearchBounds bounds) {
    using namespace detail;
    const auto begin = Clock::now();
    const std::string method = "Двунаправленный BFS";
    if (start == target) return finish(method, 0, 1, begin);

    std::queue<int> forwardQueue, backwardQueue;
    std::unordered_map<int, int> forward{{start, 0}}, backward{{target, 0}};
    forwardQueue.push(start);
    backwardQueue.push(target);

    while (!forwardQueue.empty() && !backwardQueue.empty()) {
        const bool reverse = backwardQueue.size() < forwardQueue.size();
        auto& queue = reverse ? backwardQueue : forwardQueue;
        auto& own = reverse ? backward : forward;
        const auto& other = reverse ? forward : backward;
        const auto count = queue.size();
        int best = std::numeric_limits<int>::max();

        for (std::size_t i = 0; i < count; ++i) {
            const int current = queue.front();
            queue.pop();
            const int distance = own.at(current) + 1;
            for (Operation operation : operations) {
                const auto next = nextValue(current, operation, reverse);
                if (!next || !inBounds(*next, bounds) || !own.emplace(*next, distance).second) continue;
                const auto meeting = other.find(*next);
                if (meeting != other.end()) best = std::min(best, distance + meeting->second);
                queue.push(*next);
            }
        }
        if (best != std::numeric_limits<int>::max()) {
            return finish(method, best, static_cast<int>(forward.size() + backward.size()), begin);
        }
    }
    return finish(method, -1, static_cast<int>(forward.size() + backward.size()), begin,
                  "Решение не найдено в выбранном диапазоне.");
}

}
