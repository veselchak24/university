#include "ConsoleUI.hpp"

#include <algorithm>
#include <cstdlib>
#include <exception>

state_search::SearchBounds makeBounds(int start, int target) {
    const int bound = 2 * std::max(
        std::abs(start), std::abs(target)
    ) + 32;

    return {-bound, bound};
}

int main() {
    using namespace state_search;

    console::initialize();

    console::printWelcome();

    int start, target;
    if (!console::readNumber("Начальное число: ", start) ||
        !console::readNumber("Искомое число: ", target)) return 0;

    std::vector<Operation> operations;
    if (!console::readOperations(operations)) return 0;

    try {
        const auto bounds = makeBounds(start, target);
        const std::vector<SearchResult> results{
            breadthFirstSearch(start, target, operations, bounds),
            reverseBreadthFirstSearch(start, target, operations, bounds),
            bidirectionalBreadthFirstSearch(start, target, operations, bounds)
        };
        console::printResults(start, target, results);
    } catch (const std::exception& error) {
        console::printSearchError(error.what());
        return 1;
    }
}



