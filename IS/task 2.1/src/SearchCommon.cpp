#include "SearchInternal.hpp"

#include <utility>

namespace state_search::detail {

bool inBounds(int value, SearchBounds bounds) {
    return value >= bounds.min_value && value <= bounds.max_value;
}

std::optional<int> nextValue(int value, Operation operation, bool reverse) {
    switch (operation) {
    case Operation::Add3: return reverse ? value - 3 : value + 3;
    case Operation::Multiply2:
        if (!reverse) return value * 2;
        if (value % 2 == 0) return value / 2;
        return std::nullopt;
    case Operation::Subtract2: return reverse ? value + 2 : value - 2;
    }
    return std::nullopt;
}

SearchResult finish(const std::string& method, int length, int visited,
                    Clock::time_point begin, std::string message) {
    return {method, length, visited, Clock::now() - begin, std::move(message)};
}

}
