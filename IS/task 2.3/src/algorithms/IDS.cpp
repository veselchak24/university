#include "SearchCommon.hpp"

namespace missionaries::algorithms {

SearchResult ids(const Problem& problem, const State& start) {
    return depthSearch(problem, start, true);
}

}
