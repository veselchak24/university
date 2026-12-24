#include "Puzzle.hpp"
#include "SearchCommon.hpp"

#include <iostream>
#include <string>

int main() {
    std::string line;
    while (std::getline(std::cin, line)) {
        const auto parsed = fifteen::parsePosition(line);
        if (!parsed.state || !fifteen::isSolvable(*parsed.state)) {
            std::cout << "-1 -1\n" << std::flush;
            continue;
        }
        const auto result = fifteen::algorithms::aStar(*parsed.state);
        if (!result.found) {
            std::cout << "-1 -1\n" << std::flush;
            continue;
        }
        const int direction = result.path.empty() ? -1 : static_cast<int>(result.path.front().direction);
        std::cout << result.path.size() << ' ' << direction << '\n' << std::flush;
    }
}
