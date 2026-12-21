#pragma once

#include <array>
#include <optional>
#include <string>
#include <vector>

// Размер доски по каждой стороне: 15 клеток.
inline constexpr int BoardSize = 15;
// Значение ячейки, которая пока не занята ни одним игроком.
inline constexpr int Empty = -1;

// Координаты хода задаются нулевой строкой и столбцом внутри программы.
struct Move {
    int row{};
    int column{};
};

class Gomoku {
public:
    // Создаёт пустую доску перед началом партии.
    Gomoku();
    // Возвращает содержимое клетки или специальное значение для координат вне доски.
    [[nodiscard]] int at(int row, int column) const;
    // Даёт AI доступ ко всем клеткам для генерации возможных ходов.
    [[nodiscard]] const std::array<int, BoardSize * BoardSize>& cells() const { return cells_; }
    // Ставит фишку игрока, если ход допустим и клетка свободна.
    [[nodiscard]] bool place(Move move, int player);
    // Отменяет последний ход и возвращает false, если история пуста.
    [[nodiscard]] bool undoLast();
    // Возвращает номер победившего игрока или -1, если победы ещё нет.
    [[nodiscard]] int winner() const;
    // Проверяет, остались ли на доске пустые клетки.
    [[nodiscard]] bool full() const;
    // Возвращает журнал ходов, чтобы поддерживать отмену последнего действия.
    [[nodiscard]] const std::vector<std::pair<Move, int>>& history() const { return history_; }
private:
    // Хранит состояние всех 225 клеток; индекс вычисляется как row * BoardSize + column.
    std::array<int, BoardSize * BoardSize> cells_{};
    // Сохраняет ходы и игроков в порядке совершения для undoLast.
    std::vector<std::pair<Move, int>> history_;
};

// Разбирает пользовательскую координату вроде b12 в нулевые индексы строки и столбца.
[[nodiscard]] std::optional<Move> parseMove(const std::string& text);
// Преобразует внутренние координаты хода обратно в видимую буквенно-числовую запись.
[[nodiscard]] std::string formatMove(Move move);
// Рисует буквенные столбцы, номера строк и символы фишек.
void printBoard(const Gomoku& game);
