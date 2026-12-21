#include "Console.hpp"

#include <array>
#include <iostream>
#include <limits>

#include <Windows.h>

constexpr int maxInt = (std::numeric_limits<int>::max)();

// Читает размеры задачи и запускает три алгоритма поиска для сравнения.
int main() {
    // Устанавливаем UTF-8-кодовую страницу для русских запросов и сообщений.
    SetConsoleCP(CP_UTF8);
    SetConsoleOutputCP(CP_UTF8);

    // Сохраняем исходные числа в широком типе, чтобы проверить переполнение int до преобразования.
    long long missionariesInput{};
    long long cannibalsInput{};
    
    std::cout << "Введите число миссионеров: "; //  и людоедов через пробел: ";
    if (!(std::cin >> missionariesInput)) {
        std::cerr << "Ошибка: введите неотрицательное число\n";
        return 1;
    }

    std::cout << "Введите число людоедов: ";
    if (!(std::cin >> cannibalsInput)) {
        std::cerr << "Ошибка: введите неотрицательное число\n";
        return 1;
    }

    if (missionariesInput < 0 || cannibalsInput < 0 ||
        missionariesInput > maxInt ||
        cannibalsInput > maxInt) {
        std::cerr << "Ошибка: введите два неотрицательных целых числа, не превышающих " << maxInt << std::endl;
        return 1;
    }

    // Создаём условие задачи из проверенных и безопасно преобразованных чисел.
    const missionaries::Problem problem{
        static_cast<int>(missionariesInput),
        static_cast<int>(cannibalsInput),
    };
    // Начальное состояние помещает всех людей и лодку на левый берег.
    const missionaries::State start = missionaries::initialState(problem);
    // Отклоняем исходную позицию, если она нарушает правила безопасности.
    if (!missionaries::isSafeState(start, problem)) {
        std::cout << "Начальная позиция недопустима: на левом берегу людоедов больше, "
                     "чем миссионеров.\n";
        return 1;
    }

    std::cout << "М — миссионеры, Л — людоеды; берега показаны как [М, Л].\n";
    // Список методов, которые нужно сравнить на одной и той же задаче.
    constexpr std::array algorithms{
        missionaries::Algorithm::BFS,
        missionaries::Algorithm::DFS,
        missionaries::Algorithm::IDS,
    };

    // Запускаем каждый алгоритм и печатаем его результат.
    for (const missionaries::Algorithm algorithm : algorithms) {
        // Получаем путь и статистику выбранного поиска.
        const missionaries::SearchResult result = missionaries::solve(algorithm, problem, start);
        // Показываем результат рядом с названием алгоритма.
        missionaries::console::printResult(algorithm, problem, start, result);
    }

    // Завершаем программу без ошибки после вывода сравнений.
    return 0;
}
