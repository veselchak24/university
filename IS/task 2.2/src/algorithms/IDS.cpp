#include "SearchCommon.hpp"

namespace fifteen::algorithms {

SearchResult ids(const State& start) {
    return depthSearch(start, DepthMode::IDS);
}

}

