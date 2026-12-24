#pragma once

#include "Gomoku.hpp"

class GomokuAI {
public:
    explicit GomokuAI(int searchDepth = 3, int candidateLimit = 8);
    [[nodiscard]] Move chooseMove(const Gomoku& position, int player) const;
private:
    int depth_;
    int candidateLimit_;
};
