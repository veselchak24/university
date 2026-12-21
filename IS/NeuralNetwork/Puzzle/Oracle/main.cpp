#include "Puzzle.hpp" // Представление позиции из предыдущей лабораторной.
#include "SearchCommon.hpp" // Реализация A* и её результат.

#include <iostream> // Построчный протокол обмена.
#include <string> // Шестнадцатеричная запись позиции.

int main() {
    std::string line; // Одна позиция на запрос.
    while (std::getline(std::cin, line)) {
        const auto parsed = fifteen::parsePosition(line); // Проверяем запись.
        if (!parsed.state || !fifteen::isSolvable(*parsed.state)) {
            std::cout << "-1 -1\n" << std::flush; // Неверная или нерешаемая позиция.
            continue;
        }
        const auto result = fifteen::algorithms::aStar(*parsed.state); // Ищем кратчайший путь.
        if (!result.found) {
            std::cout << "-1 -1\n" << std::flush; // В том числе при достижении лимита поиска.
            continue;
        }
        const int direction = result.path.empty() ? -1 : static_cast<int>(result.path.front().direction);
        std::cout << result.path.size() << ' ' << direction << '\n' << std::flush; // Длина и ход пустой клетки.
    }
}
