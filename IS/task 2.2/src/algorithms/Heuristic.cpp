#include "Search.hpp"

#include <cstdlib>

namespace fifteen {
namespace {
int tileValue(char tile) noexcept {
    return tile <= '9' ? tile - '0' : tile - 'A' + 10;
}
}

int manhattanDistance(const State& state) noexcept {
    int distance = 0;

    for (int index = 0; index < 16; ++index) {
        if (state[index] == '0') {
            continue;
        }

        const int goalIndex = tileValue(state[index]) - 1;

        distance += std::abs(index / 4 - goalIndex / 4);

        distance += std::abs(index % 4 - goalIndex % 4);
    }

    return distance;
}

}

