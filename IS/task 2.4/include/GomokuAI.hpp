#pragma once

#include "Gomoku.hpp"

class GomokuAI {
public:
    // Ограничивает глубину и число ходов, чтобы управление размером minimax было предсказуемым.
    explicit GomokuAI(int searchDepth = 3, int candidateLimit = 8);
    // Возвращает ход, который AI считает лучшим для переданного игрока.
    [[nodiscard]] Move chooseMove(const Gomoku& position, int player) const;
private:
    // Максимальное число полуходов в рекурсивном поиске.
    int depth_;
    // Максимальное количество кандидатов на каждом уровне поиска.
    int candidateLimit_;
};
