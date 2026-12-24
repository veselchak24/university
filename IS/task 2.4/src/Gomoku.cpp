#include "Gomoku.hpp"

#include <cctype>
#include <iostream>

Gomoku::Gomoku() { cells_.fill(Empty); }

int Gomoku::at(int row, int column) const {
    if (row < 0 || row >= BoardSize || column < 0 || column >= BoardSize) return -2;
    return cells_[static_cast<std::size_t>(row * BoardSize + column)];
}

bool Gomoku::place(Move move, int player) {
    if (player < 0 || player > 1 || at(move.row, move.column) != Empty) return false;
    cells_[static_cast<std::size_t>(move.row * BoardSize + move.column)] = player;
    history_.emplace_back(move, player);
    return true;
}

bool Gomoku::undoLast() {
    if (history_.empty()) return false;
    const auto [move, player] = history_.back();
    (void)player;
    cells_[static_cast<std::size_t>(move.row * BoardSize + move.column)] = Empty;
    history_.pop_back();
    return true;
}

int Gomoku::winner() const {
    constexpr int directions[4][2]{{0,1},{1,0},{1,1},{1,-1}};
    for (int row = 0; row < BoardSize; ++row) for (int col = 0; col < BoardSize; ++col) {
        const int player = at(row, col);
        if (player == Empty) continue;
        for (const auto& direction : directions) {
            int count = 1;
            for (int step = 1; step < 5; ++step)
                if (at(row + direction[0] * step, col + direction[1] * step) == player) ++count;
                else break;
            if (count >= 5) return player;
        }
    }
    return -1;
}

bool Gomoku::full() const {
    for (const int cell : cells_) if (cell == Empty) return false;
    return true;
}

std::optional<Move> parseMove(const std::string& text) {
    if (text.size() < 2 || text.size() > 3 || !std::isalpha(static_cast<unsigned char>(text[0]))) return std::nullopt;
    const char columnChar = static_cast<char>(std::tolower(static_cast<unsigned char>(text[0])));
    const int column = columnChar - 'a';
    int row = 0;
    try { row = std::stoi(text.substr(1)) - 1; } catch (...) { return std::nullopt; }
    if (column < 0 || column >= BoardSize || row < 0 || row >= BoardSize) return std::nullopt;
    return Move{row, column};
}

std::string formatMove(Move move) {
    return std::string(1, static_cast<char>('a' + move.column)) + std::to_string(move.row + 1);
}

void printBoard(const Gomoku& game) {
    std::cout << "   ";
    for (int col = 0; col < BoardSize; ++col) std::cout << static_cast<char>('a' + col) << ' ';
    std::cout << '\n';
    for (int row = 0; row < BoardSize; ++row) {
        std::cout.width(2); std::cout << row + 1 << ' ';
        for (int col = 0; col < BoardSize; ++col) {
            const int value = game.at(row, col);
            std::cout << (value == 0 ? "X " : value == 1 ? "O " : ". ");
        }
        std::cout << '\n';
    }
}
