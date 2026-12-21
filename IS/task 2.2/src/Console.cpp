#include "Console.hpp"

#include <iostream>

#include <Windows.h>

namespace fifteen::console {


void initialize() {
    SetConsoleCP(CP_UTF8);
    SetConsoleOutputCP(CP_UTF8);
}


void printResult(Algorithm algorithm, const State& start, const SearchResult& result) {

    std::cout << "\nАлгоритм: " << algorithmName(algorithm) << '\n';
    std::cout << "Посещено состояний: " << result.visitedNodes << '\n';


    if (!result.found) {

        if (result.limitReached) {
            std::cout << "Поиск остановлен: достигнут предел поиска. Узлов не более " << maxVisitedNodes
                      << " состояний.\n";

        } else {
            std::cout << "Решение не найдено в заданных ограничениях.\n";
        }

        return;
    }


    if (!result.guaranteedMinimal) {
        std::cout << "Минимальность длины пути не гарантируется.\n";
    }

    std::cout << "Длина решения: " << result.path.size() << '\n';

    std::cout << "0: " << start << '\n';

    for (std::size_t index = 0; index < result.path.size(); ++index) {

        const PathStep& step = result.path[index];
        std::cout << index + 1 << ". " << directionName(step.direction)
                  << " -> " << step.state << '\n';
    }
}

}


