#include "SearchCommon.hpp"

namespace fifteen::algorithms {

SearchResult idaStar(const State& start) {
    return depthSearch(start, DepthMode::IDAStar);
}

}

