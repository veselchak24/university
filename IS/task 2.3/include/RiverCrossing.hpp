#pragma once

#include <cstddef>
#include <cstdint>
#include <vector>

namespace missionaries {

// Запоминает, на каком берегу находится лодка.
enum class Bank : std::uint8_t { Left, Right };

// Задаёт общее количество миссионеров и каннибалов в задаче.
struct Problem {
    int missionariesTotal{};
    int cannibalsTotal{};
};

// Описывает состояние: сколько людей осталось слева и где находится лодка.
struct State {
    int missionariesLeft{};
    int cannibalsLeft{};
    Bank boatBank{Bank::Left};

    // Сравнивает все поля состояния, чтобы алгоритмы могли обнаруживать повторные узлы.
    bool operator==(const State&) const = default;
};

// Содержит число пассажиров одного рейса и получившееся после него состояние.
struct Move {
    int missionaries{};
    int cannibals{};
    State state;
};

// Вычисляет хеш состояния для хранения в unordered_map и unordered_set.
struct StateHash {
    std::size_t operator()(const State& state) const noexcept;
};

// Создаёт начальное состояние, где все люди и лодка находятся слева.
State initialState(const Problem& problem) noexcept;
// Проверяет, находятся ли все люди справа, то есть достигнута ли цель.
bool isGoalState(const State& state) noexcept;
// Проверяет числовые границы и безопасность обоих берегов.
bool isSafeState(const State& state, const Problem& problem) noexcept;
// Формирует допустимые рейсы лодки вместимостью один или два человека.
std::vector<Move> legalMoves(const State& state, const Problem& problem);

} // namespace missionaries
