#include "Minimax.hpp"
#include "GomokuConsole.hpp"

#include <charconv>
#include <iostream>
#include <limits>
#include <string>
#include <vector>

int main(int argc, char** argv) {
    if (argc == 2 && std::string(argv[1]) == "play") return runHumanGame();
    if (argc >= 2) {
        const char* text = argv[argc - 1];
        int color = -1;
        const auto result = std::from_chars(text, text + std::char_traits<char>::length(text), color);
        if (result.ec == std::errc{} && *result.ptr == '\0' && (color == 0 || color == 1))
            return runBotProtocol(color);
        if (std::string(argv[1]) != "minimax") {
            std::cerr << "Использование: task_2_4 [minimax | play | цвет_бота(0|1)]\n";
            return 1;
        }
    }
    int depth = 0;
    int branchingFactor = 0;
    if (!(std::cin >> depth >> branchingFactor)) {
        std::cerr << "Ожидаются глубина D и ветвление B.\n";
        return 1;
    }
    if (depth < 1 || depth >= 15 || branchingFactor < 1 || branchingFactor >= 15) {
        std::cerr << "Ограничения: 0 < D < 15 и 0 < B < 15.\n";
        return 1;
    }

    std::size_t count = 1;
    for (int i = 0; i < depth; ++i) {
        count *= static_cast<std::size_t>(branchingFactor);
    }
    if (count >= 3500) {
        std::cerr << "Количество листьев должно быть меньше 3500.\n";
        return 1;
    }

    std::vector<int> scores(count);
    for (int& score : scores) {
        if (!(std::cin >> score) || score <= -1000 || score >= 1000) {
            std::cerr << "Не хватает оценок или оценка выходит за ограничения (-1000, 1000).\n";
            return 1;
        }
    }

    try {
        const auto result = solveMinimax(depth, branchingFactor, scores);
        std::cout << result.score << ' ' << result.visitedNodes << '\n';
    } catch (const std::exception& error) {
        std::cerr << error.what() << '\n';
        return 1;
    }
}
