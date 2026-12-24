#pragma once

#include <array>
#include <optional>
#include <string>
#include <vector>

inline constexpr int BoardSize = 15;
inline constexpr int Empty = -1;

struct Move {
    int row{};
    int column{};
};

class Gomoku {
public:
    Gomoku();
    [[nodiscard]] int at(int row, int column) const;
    [[nodiscard]] const std::array<int, BoardSize * BoardSize>& cells() const { return cells_; }
    [[nodiscard]] bool place(Move move, int player);
    [[nodiscard]] bool undoLast();
    [[nodiscard]] int winner() const;
    [[nodiscard]] bool full() const;
    [[nodiscard]] const std::vector<std::pair<Move, int>>& history() const { return history_; }
private:
    std::array<int, BoardSize * BoardSize> cells_{};
    std::vector<std::pair<Move, int>> history_;
};

[[nodiscard]] std::optional<Move> parseMove(const std::string& text);
[[nodiscard]] std::string formatMove(Move move);
void printBoard(const Gomoku& game);
