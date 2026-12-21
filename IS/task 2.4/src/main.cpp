#include "Minimax.hpp"
#include "GomokuConsole.hpp"

#include <charconv>
#include <iostream>
#include <limits>
#include <string>
#include <vector>

// Запускает minimax tree demo, игру с человеком или режим протокольного бота.
int main(int argc, char** argv) {
    // Аргумент play переключает программу в интерактивную игру человек против AI.
    if (argc == 2 && std::string(argv[1]) == "play") return runHumanGame();
    // При числовом аргументе запускаем бота в цвете 0 или 1.
    if (argc >= 2) {
        // Берём последний аргумент, чтобы поддержать команду с дополнительными параметрами.
        const char* text = argv[argc - 1];
        // Сюда будет разобран цвет бота.
        int color = -1;
        // Строго разбираем всю строку как целое число.
        const auto result = std::from_chars(text, text + std::char_traits<char>::length(text), color);
        // Принимаем только цвета 0 и 1 и только если строка целиком корректна.
        if (result.ec == std::errc{} && *result.ptr == '\0' && (color == 0 || color == 1))
            return runBotProtocol(color);
        if (std::string(argv[1]) != "minimax") {
            std::cerr << "Использование: task_2_4 [minimax | play | цвет_бота(0|1)]\n";
            return 1;
        }
    }
    // В обычном режиме считываем глубину дерева и число потомков каждого узла.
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

    // Считаем число листьев B^D, ожидаемых во входных оценках.
    std::size_t count = 1;
    // Умножаем число листьев на фактор ветвления для каждого уровня.
    for (int i = 0; i < depth; ++i) {
        count *= static_cast<std::size_t>(branchingFactor);
    }
    if (count >= 3500) {
        std::cerr << "Количество листьев должно быть меньше 3500.\n";
        return 1;
    }

    // Создаём массив оценок листьев для дерева поиска.
    std::vector<int> scores(count);
    // Считываем оценку каждого листа и ограничиваем допустимые значения.
    for (int& score : scores) {
        if (!(std::cin >> score) || score <= -1000 || score >= 1000) {
            std::cerr << "Не хватает оценок или оценка выходит за ограничения (-1000, 1000).\n";
            return 1;
        }
    }

    // Ошибки проверки параметров минимакса показываем как сообщения, а не аварийное завершение.
    try {
        // Запускаем minimax и alpha-beta отсечение на введённом дереве.
        const auto result = solveMinimax(depth, branchingFactor, scores);
        // Печатаем корневую оценку и число посещённых узлов.
        std::cout << result.score << ' ' << result.visitedNodes << '\n';
    } catch (const std::exception& error) {
        // Выводим причину некорректного ввода.
        std::cerr << error.what() << '\n';
        return 1;
    }
}
