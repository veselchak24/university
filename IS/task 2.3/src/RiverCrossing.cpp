#include "RiverCrossing.hpp"

#include <functional>

namespace missionaries {
namespace {

// На берегу безопасно, если там нет миссионеров или миссионеров не меньше, чем каннибалов.
bool safeOnBank(int missionaries, int cannibals) noexcept {
    return missionaries == 0 || missionaries >= cannibals;
}

} // namespace

// Смешивает хеши чисел слева и стороны лодки, чтобы хеш-таблицы различали состояния.
std::size_t StateHash::operator()(const State& state) const noexcept {
    // Начинаем хеш с количества миссионеров слева.
    std::size_t seed = std::hash<int>{}(state.missionariesLeft);
    // Добавляем число каннибалов, смешивая его со значением seed.
    seed ^= std::hash<int>{}(state.cannibalsLeft) + 0x9e3779b9U +
            (seed << 6U) + (seed >> 2U);
    seed ^= std::hash<unsigned>{}(static_cast<unsigned>(state.boatBank)) +
            0x9e3779b9U + (seed << 6U) + (seed >> 2U);
    // Возвращаем общий хеш состояния.
    return seed;
}

// Формирует исходную позицию задачи, в которой все участники находятся слева.
State initialState(const Problem& problem) noexcept {
    return {problem.missionariesTotal, problem.cannibalsTotal, Bank::Left};
}

// Условие цели выполнено, когда на левом берегу не осталось людей.
bool isGoalState(const State& state) noexcept {
    return state.missionariesLeft == 0 && state.cannibalsLeft == 0;
}

// Проверяет, что состояние помещается в задачу и ни на одном берегу каннибалы не превосходят миссионеров.
bool isSafeState(const State& state, const Problem& problem) noexcept {
    // Отклоняем отрицательное количество людей, выход за исходные totals и неизвестное значение берега.
    if (problem.missionariesTotal < 0 || problem.cannibalsTotal < 0 ||
        state.missionariesLeft < 0 ||
        state.missionariesLeft > problem.missionariesTotal ||
        state.cannibalsLeft < 0 ||
        state.cannibalsLeft > problem.cannibalsTotal ||
        (state.boatBank != Bank::Left && state.boatBank != Bank::Right)) {
        return false;
    }

    // Вычисляем количество миссионеров на правом берегу из общего числа.
    const int missionariesRight = problem.missionariesTotal - state.missionariesLeft;
    // Аналогично находим число каннибалов справа.
    const int cannibalsRight = problem.cannibalsTotal - state.cannibalsLeft;
    // Оба берега должны оставаться безопасными независимо друг от друга.
    return safeOnBank(state.missionariesLeft, state.cannibalsLeft) &&
           safeOnBank(missionariesRight, cannibalsRight);
}

// Перечисляет все безопасные перемещения лодки из текущего состояния.
std::vector<Move> legalMoves(const State& state, const Problem& problem) {
    // Не генерируем переходы из состояния, которое уже нарушает правила задачи.
    if (!isSafeState(state, problem)) {
        return {};
    }

    // Если лодка слева, перевозка идёт вправо; иначе — обратно.
    const bool movingRight = state.boatBank == Bank::Left;
    // Определяем, сколько миссионеров доступно на берегу с лодкой.
    const int availableMissionaries = movingRight
        ? state.missionariesLeft
        : problem.missionariesTotal - state.missionariesLeft;
    const int availableCannibals = movingRight
        ? state.cannibalsLeft
        : problem.cannibalsTotal - state.cannibalsLeft;

    // За один рейс лодка перевозит максимум двух пассажиров, поэтому резервируем пять возможных комбинаций.
    std::vector<Move> moves;
    moves.reserve(5);

    // Перебираем количество миссионеров в лодке от нуля до двух.
    for (int missionaries = 0; missionaries <= 2; ++missionaries) {
        // Перебираем количество каннибалов, проверяя все комбинации пассажиров.
        for (int cannibals = 0; cannibals <= 2 - missionaries; ++cannibals) {
            // Считаем полное число пассажиров для проверки вместимости лодки.
            const int passengers = missionaries + cannibals;
            // Исключаем пустой рейс, перегрузку и пассажиров, которых нет у лодки.
            if (passengers < 1 ||
                missionaries > availableMissionaries ||
                cannibals > availableCannibals) {
                continue;
            }

            // Копируем состояние, чтобы применить рейс, не меняя исходный узел.
            State next = state;
            // При движении вправо пассажиры покидают левый берег, а лодка оказывается справа.
            if (movingRight) {
                next.missionariesLeft -= missionaries;
                next.cannibalsLeft -= cannibals;
                next.boatBank = Bank::Right;
            // При движении влево пассажиры возвращаются на левый берег вместе с лодкой.
            } else {
                next.missionariesLeft += missionaries;
                next.cannibalsLeft += cannibals;
                next.boatBank = Bank::Left;
            }

            // Пересчитываем число миссионеров справа после рейса.
            const int missionariesRight = problem.missionariesTotal - next.missionariesLeft;
            // Пересчитываем число каннибалов справа.
            const int cannibalsRight = problem.cannibalsTotal - next.cannibalsLeft;
            // Добавляем рейс только если оба берега останутся безопасными.
            if (safeOnBank(next.missionariesLeft, next.cannibalsLeft) &&
                safeOnBank(missionariesRight, cannibalsRight)) {
                // Сохраняем состав пассажиров и новое состояние для алгоритма поиска.
                moves.push_back({missionaries, cannibals, next});
            }
        }
    }

    // Возвращаем все легальные соседние состояния.
    return moves;
}

} // namespace missionaries
