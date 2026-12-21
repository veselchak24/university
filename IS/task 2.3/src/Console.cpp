#include "Console.hpp"

#include <iostream>

namespace missionaries::console {
namespace {

// Показывает число людей на обоих берегах и направление лодки.
void printState(const State& state, const Problem& problem) {
    // Получаем число миссионеров, уже перевезённых на правый берег.
    const int missionariesRight = problem.missionariesTotal - state.missionariesLeft;
    // Получаем число каннибалов, уже находящихся справа.
    const int cannibalsRight = problem.cannibalsTotal - state.cannibalsLeft;
    // Выбираем стрелку по текущему берегу лодки.
    const char* boatArrow = state.boatBank == Bank::Left ? "←" : "→";

    // Печатаем краткую схему состояния без перевода её обратно в другой формат.
    std::cout << "левый [М=" << state.missionariesLeft << ", Л="
              << state.cannibalsLeft << "] правый [М=" << missionariesRight
              << ", Л=" << cannibalsRight << "] лодка " << boatArrow;
}

} // namespace

// Выводит статистику метода и по шагам показывает весь план переправ.
void printResult(Algorithm algorithm, const Problem& problem, const State& start,
                 const SearchResult& result) {
    // Сначала показываем название алгоритма.
    std::cout << "\n" << algorithmName(algorithm) << " | ";

    // Отдельно обрабатываем неудачу: в этом случае последовательности ходов нет.
    if (!result.found) {
        // Показываем, сколько состояний успел проверить поиск.
        std::cout << "решение не найдено | посещено: " << result.visitedNodes;
        // Уточняем причину, если алгоритм остановился по защитному лимиту.
        if (result.limitReached) {
            std::cout << " | достигнут лимит поиска (" << maxVisitedNodes
                      << " состояний";
            // DFS/IDS также ограничиваются максимальной глубиной.
            if (algorithm != Algorithm::BFS) {
                std::cout << ", глубина " << maxSearchDepth;
            }
            std::cout << ')';
        }
        std::cout << '\n';
        return;
    }

    // Отмечаем, гарантирует ли выбранный алгоритм кратчайший план.
    if (result.guaranteedMinimal) {
        std::cout << "кратчайший план: " << result.path.size() << " переправ";
    } else {
        std::cout << "план: " << result.path.size()
                  << " переправ";
    }
    // Дополняем сводку количеством посещённых состояний.
    std::cout << " | посещено: " << result.visitedNodes << '\n';

    // Нумеруем начальную конфигурацию нулевым шагом.
    std::cout << "  0. старт | ";
    printState(start, problem);
    std::cout << '\n';

    // Отображаем последовательно каждое перевезённое состояние.
    for (std::size_t index = 0; index < result.path.size(); ++index) {
        // Берём пассажиров и положение лодки после очередной переправы.
        const Move& move = result.path[index];
        // Печатаем номер рейса перед состоянием.
        std::cout << "  " << index + 1 << ". ";
        std::cout << "пассажиры [М=" << move.missionaries << ", Л=" << move.cannibals
                  << "] | ";
        printState(move.state, problem);
        std::cout << '\n';
    }
}

} // namespace missionaries::console

