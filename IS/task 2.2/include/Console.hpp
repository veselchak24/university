#pragma once

#include "Search.hpp"

namespace fifteen::console {


void initialize();

void printResult(Algorithm algorithm, const State& start, const SearchResult& result);

}

