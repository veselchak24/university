#pragma once

#include <chrono>
#include <optional>
#include <string>
#include <vector>

namespace state_search {

enum class Operation { Add3, Multiply2, Subtract2 };

struct SearchResult {
    std::string method;
    int length;
    int visited_nodes;
    std::chrono::nanoseconds elapsed;
    std::string message;
};

struct SearchBounds {
    int min_value;
    int max_value;
};

std::optional<Operation> parseOperationToken(const std::string& token);
SearchResult breadthFirstSearch(int start, int target,
    const std::vector<Operation>& operations, SearchBounds bounds);
SearchResult reverseBreadthFirstSearch(int start, int target,
    const std::vector<Operation>& operations, SearchBounds bounds);
SearchResult bidirectionalBreadthFirstSearch(int start, int target,
    const std::vector<Operation>& operations, SearchBounds bounds);

}
