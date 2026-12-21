#pragma once

#include "Search.hpp"

#include <string_view>

namespace state_search::console {

void initialize();
void printWelcome();
bool readNumber(std::string_view prompt, int& value);
bool readOperations(std::vector<Operation>& operations);

void printResults(int start, int target, const std::vector<SearchResult>& results);
void printSearchError(std::string_view message);


}



