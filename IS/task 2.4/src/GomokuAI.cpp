#include "GomokuAI.hpp"

#include <algorithm>
#include <limits>
#include <vector>

namespace {
// Оценка, которая намного превосходит обычные оценки и обозначает выигрыш.
constexpr int WinScore = 100000000;

// Переводит число своих и чужих фишек в линии в числовую оценку для AI.
int lineValue(int own, int other) {
    // Заблокированная обоими игроками линия не поможет ни одной стороне.
    if (own > 0 && other > 0) return 0;
    constexpr int values[]{0, 3, 18, 140, 4000, WinScore};
    return own > 0 ? values[own] : -values[other];
}

// Оценивает доску с точки зрения заданного игрока по выигрышам и потенциальным пятёркам.
int evaluate(const Gomoku& board, int player) {
    // Немедленный выигрыш имеет максимальную положительную оценку.
    const int winner = board.winner();
    if (winner == player) return WinScore;
    if (winner == 1 - player) return -WinScore;
    // Накопитель эвристической оценки открытых линий.
    int score = 0;
    // Просматриваем горизонтальные, вертикальные и диагональные отрезки.
    constexpr int directions[4][2]{{0,1},{1,0},{1,1},{1,-1}};
    for (int row = 0; row < BoardSize; ++row) for (int col = 0; col < BoardSize; ++col)
        for (const auto& d : directions) {
            // Определяем координаты конца пяти клеток данного направления.
            const int endRow = row + 4 * d[0], endCol = col + 4 * d[1];
            // Пропускаем отрезки, которые выходят за пределы поля.
            if (endRow < 0 || endRow >= BoardSize || endCol < 0 || endCol >= BoardSize) continue;
            // Считаем свои фишки и фишки соперника внутри пяти клеток.
            int own = 0, other = 0;
            // Проверяем каждую клетку потенциальной выигрышной линии.
            for (int k = 0; k < 5; ++k) {
                const int cell = board.at(row + k * d[0], col + k * d[1]);
                // Учитываем фишки оцениваемого игрока.
                if (cell == player) ++own;
                // Отдельно считаем фишки соперника, блокирующие эту линию.
                else if (cell == 1 - player) ++other;
            }
            // Добавляем оценку линии с учётом того, блокирует ли её соперник.
            score += lineValue(own, other);
        }
    // Возвращаем суммарную оценку всех потенциальных линий.
    return score;
}

// Формирует ограниченный список пустых клеток вокруг существующих фишек.
std::vector<Move> candidates(const Gomoku& board) {
    // Проверяем, сделан ли уже первый ход.
    bool hasStone = false;
    // Ищем на доске хотя бы одну занятую клетку.
    for (int cell : board.cells()) if (cell != Empty) { hasStone = true; break; }
    if (!hasStone) return {{BoardSize / 2, BoardSize / 2}};
    // Сюда добавляем локальные кандидатные ходы.
    std::vector<Move> result;
    // Отмечаем уже добавленные клетки, чтобы соседство нескольких фишек не дублировало ход.
    std::array<bool, BoardSize * BoardSize> seen{};
    // Просматриваем доску и находим все существующие фишки.
    for (int row = 0; row < BoardSize; ++row) for (int col = 0; col < BoardSize; ++col) {
        // Пустая клетка сама не задаёт область поиска.
        if (board.at(row, col) == Empty) continue;
        // Добавляем позиции в радиусе двух клеток, где обычно есть тактические ответы.
        for (int dr = -2; dr <= 2; ++dr) for (int dc = -2; dc <= 2; ++dc) {
            // Считаем абсолютные координаты кандидата.
            const int r = row + dr, c = col + dc;
            // Не рассматриваем занятые или выходящие за поле позиции.
            if (board.at(r, c) != Empty) continue;
            // Переводим координаты в индекс массива пометок.
            const auto idx = static_cast<std::size_t>(r * BoardSize + c);
            // Сохраняем пустую клетку только один раз.
            if (!seen[idx]) { seen[idx] = true; result.push_back({r, c}); }
        }
    }
    // Возвращаем уменьшенный набор ходов для ограничения ветвления minimax.
    return result;
}

// Рекурсивный minimax с alpha-beta отсечением оценивает ходы до заданной глубины.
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
    // Проверяем, закончилась ли игра до продолжения рекурсии.
    const int winner = board.winner();
    // Чем быстрее победил исходный игрок, тем выше оценка.
    if (winner == rootPlayer) return WinScore + depth;
    if (winner == 1 - rootPlayer) return -WinScore - depth;
    if (depth == 0 || board.full()) return evaluate(board, rootPlayer);
    // Сужаем выбор ходов до локальных кандидатов.
    const auto ranked = rankedMoves(board, player, rootPlayer);
    if (ranked.empty()) return evaluate(board, rootPlayer);
    const bool maximizing = player == rootPlayer;
    int best = maximizing ? std::numeric_limits<int>::min() : std::numeric_limits<int>::max();
    // Рассматриваем не больше candidateLimit наиболее перспективных ходов.
    for (std::size_t i = 0; i < ranked.size() && i < static_cast<std::size_t>(candidateLimit); ++i) {
        // Применяем выбранный ход перед рекурсивным анализом.
        (void)board.place(ranked[i].move, player);
        const int value = search(board, 1 - player, rootPlayer, depth - 1, alpha, beta, candidateLimit);
        (void)board.undoLast();
        best = maximizing ? std::max(best, value) : std::min(best, value);
        if (maximizing) alpha = std::max(alpha, best); else beta = std::min(beta, best);
        if (alpha >= beta) break;
    }
    // Возвращаем minimax-оценку лучшего рассмотренного продолжения.
    return best;
}
}

// Нормализует глубину поиска и число рассматриваемых ходов в безопасные диапазоны.
GomokuAI::GomokuAI(int searchDepth, int candidateLimit)
    : depth_(std::max(1, searchDepth)), candidateLimit_(std::clamp(candidateLimit, 1, 16)) {}

// Выбирает ход с максимальной оценкой для текущего игрока.
Move GomokuAI::chooseMove(const Gomoku& position, int player) const {
    // Копируем позицию, чтобы поисковая симуляция не меняла игровую доску пользователя.
    Gomoku board = position;
    // Получаем пустые клетки рядом с уже сыгранными фишками.
    const auto ranked = rankedMoves(board, player, player);
    if (ranked.empty()) return {0, 0};
    Move bestMove = ranked.front().move;
    // Лучший результат пока равен наименьшему возможному значению.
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


