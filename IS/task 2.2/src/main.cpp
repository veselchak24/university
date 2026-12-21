#include "Console.hpp"

#include <iostream>
#include <string>


int main() {

    fifteen::console::initialize();
    std::cout << "Пятнашки: введите позицию из 16 шестнадцатеричных символов.\n"
                 "Пустая клетка — 0, цель — 123456789ABCDEF0.\n"
                 "Позиция: ";


    std::string input;

    if (!std::getline(std::cin, input)) {
        return 0;
    }


    const fifteen::ParseResult parsed = fifteen::parsePosition(input);

    if (!parsed.state) {
        std::cout << "Ошибка: " << parsed.error << '\n';
        return 1;
    }

    if (!fifteen::isSolvable(*parsed.state)) {
        std::cout << "Позиция корректна, но решения не существует.\n";
        return 0;
    }


    std::cout << "Алгоритм (1=BFS, 2=DFS, 3=IDS, 4=A*, 5=IDA*): ";

    std::string choice;

    if (!std::getline(std::cin, choice) || choice.size() != 1 ||
        choice[0] < '1' || choice[0] > '5') {
        std::cout << "Нужно ввести число от 1 до 5.\n";
        return 1;
    }


    const auto algorithm = static_cast<fifteen::Algorithm>(choice[0] - '1');

    const fifteen::SearchResult result = fifteen::solve(algorithm, *parsed.state);

    fifteen::console::printResult(algorithm, *parsed.state, result);
    return 0;
}

