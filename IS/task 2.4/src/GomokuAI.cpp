#include "GomokuAI.hpp"

#include <algorithm>
#include <limits>
#include <vector>

namespace {
constexpr int WinScore = 100000000;

int lineValue(int own, int other) {
    if (own > 0 && other > 0) return 0;
    constexpr int values[]{0, 3, 18, 140, 4000, WinScore};
    return own > 0 ? values[own] : -values[other];
}

int evaluate(const Gomoku& board, int player) {
    const int winner = board.winner();
    if (winner == player) return WinScore;
    if (winner == 1 - player) return -WinScore;
    int score = 0;
    constexpr int directions[4][2]{{0,1},{1,0},{1,1},{1,-1}};
    for (int row = 0; row < BoardSize; ++row) for (int col = 0; col < BoardSize; ++col)
        for (const auto& d : directions) {
            const int endRow = row + 4 * d[0], endCol = col + 4 * d[1];
            if (endRow < 0 || endRow >= BoardSize || endCol < 0 || endCol >= BoardSize) continue;
            int own = 0, other = 0;
            for (int k = 0; k < 5; ++k) {
                const int cell = board.at(row + k * d[0], col + k * d[1]);
                if (cell == player) ++own;
                else if (cell == 1 - player) ++other;
            }
            score += lineValue(own, other);
        }
    return score;
}

std::vector<Move> candidates(const Gomoku& board) {
    bool hasStone = false;
    for (int cell : board.cells()) if (cell != Empty) { hasStone = true; break; }
    if (!hasStone) return {{BoardSize / 2, BoardSize / 2}};
    std::vector<Move> result;
    std::array<bool, BoardSize * BoardSize> seen{};
    for (int row = 0; row < BoardSize; ++row) for (int col = 0; col < BoardSize; ++col) {
        if (board.at(row, col) == Empty) continue;
        for (int dr = -2; dr <= 2; ++dr) for (int dc = -2; dc <= 2; ++dc) {
            const int r = row + dr, c = col + dc;
            if (board.at(r, c) != Empty) continue;
            const auto idx = static_cast<std::size_t>(r * BoardSize + c);
            if (!seen[idx]) { seen[idx] = true; result.push_back({r, c}); }
        }
    }
    return result;
}

struct RankedMove {
    Move move;
    int score;
};

std::vector<RankedMove> rankedMoves(Gomoku& board, int player, int rootPlayer) {
    std::vector<RankedMove> ranked;
    for (Move move : candidates(board)) {
        (void)board.place(move, player);
        ranked.push_back({move, evaluate(board, rootPlayer)});
        (void)board.undoLast();
    }
    const bool maximizing = player == rootPlayer;
    std::stable_sort(ranked.begin(), ranked.end(), [maximizing](const auto& a, const auto& b) {
        return maximizing ? a.score > b.score : a.score < b.score;
    });
    return ranked;
}
int search(Gomoku& board, int player, int rootPlayer, int depth, int alpha, int beta, int candidateLimit) {
    const int winner = board.winner();
    if (winner == rootPlayer) return WinScore + depth;
    if (winner == 1 - rootPlayer) return -WinScore - depth;
    if (depth == 0 || board.full()) return evaluate(board, rootPlayer);
    const auto ranked = rankedMoves(board, player, rootPlayer);
    if (ranked.empty()) return evaluate(board, rootPlayer);
    const bool maximizing = player == rootPlayer;
    int best = maximizing ? std::numeric_limits<int>::min() : std::numeric_limits<int>::max();
    for (std::size_t i = 0; i < ranked.size() && i < static_cast<std::size_t>(candidateLimit); ++i) {
        (void)board.place(ranked[i].move, player);
        const int value = search(board, 1 - player, rootPlayer, depth - 1, alpha, beta, candidateLimit);
        (void)board.undoLast();
        best = maximizing ? std::max(best, value) : std::min(best, value);
        if (maximizing) alpha = std::max(alpha, best); else beta = std::min(beta, best);
        if (alpha >= beta) break;
    }
    return best;
}
}

GomokuAI::GomokuAI(int searchDepth, int candidateLimit)
    : depth_(std::max(1, searchDepth)), candidateLimit_(std::clamp(candidateLimit, 1, 16)) {}

Move GomokuAI::chooseMove(const Gomoku& position, int player) const {
    Gomoku board = position;
    const auto ranked = rankedMoves(board, player, player);
    if (ranked.empty()) return {0, 0};
    Move bestMove = ranked.front().move;
    int bestScore = std::numeric_limits<int>::min();
    int alpha = std::numeric_limits<int>::min() + 1;
    const int beta = std::numeric_limits<int>::max();
    for (std::size_t i = 0; i < ranked.size() && i < static_cast<std::size_t>(candidateLimit_); ++i) {
        (void)board.place(ranked[i].move, player);
        const int score = search(board, 1 - player, player, depth_ - 1, alpha, beta, candidateLimit_);
        (void)board.undoLast();
        if (score > bestScore) { bestScore = score; bestMove = ranked[i].move; }
        alpha = std::max(alpha, bestScore);
    }
    return bestMove;
}


