#pragma once

#include "Search.hpp"

namespace state_search::detail {

inline constexpr int max_range_size = 50'000'000;
using Clock = std::chrono::steady_clock;

bool inBounds(int value, SearchBounds bounds);
std::optional<int> nextValue(int value, Operation operation, bool reverse);
SearchResult finish(const std::string& method, int length, int visited,
                    Clock::time_point begin, std::string message = {});

}
