#include "Gomoku.hpp"

#include <cctype>
#include <iostream>

// Заполняет каждую клетку меткой Empty перед началом игры.
Gomoku::Gomoku() { cells_.fill(Empty); }

// Проверяет координаты и возвращает значение выбранной клетки.
int Gomoku::at(int row, int column) const {
    // Возвращаем sentinel для выхода за доску, чтобы вызывающий код мог безопасно проверять линии.
    if (row < 0 || row >= BoardSize || column < 0 || column >= BoardSize) return -2;
    // Преобразуем двумерную координату в индекс одномерного массива клеток.
    return cells_[static_cast<std::size_t>(row * BoardSize + column)];
}

// Ставит фишку и записывает ход в историю только при корректном игроке и пустой клетке.
bool Gomoku::place(Move move, int player) {
    // Отклоняем неверный номер игрока, координаты вне поля и занятую клетку.
    if (player < 0 || player > 1 || at(move.row, move.column) != Empty) return false;
    // Записываем игрока в выбранную клетку.
    cells_[static_cast<std::size_t>(move.row * BoardSize + move.column)] = player;
    // Запоминаем ход, чтобы его можно было отменить.
    history_.emplace_back(move, player);
    // Подтверждаем, что ход был поставлен.
    return true;
}

// Отменяет последний ход, возвращая клетку в состояние Empty.
bool Gomoku::undoLast() {
    // Если истории нет, откатывать нечего.
    if (history_.empty()) return false;
    // Извлекаем координаты и номер игрока последнего хода.
    const auto [move, player] = history_.back();
    // Игрок сейчас не нужен, но распаковка сохраняет структуру записи истории.
    (void)player;
    // Освобождаем клетку, чтобы следующий ход мог её занять.
    cells_[static_cast<std::size_t>(move.row * BoardSize + move.column)] = Empty;
    // Удаляем отменённый ход из журнала.
    history_.pop_back();
    // Сообщаем, что отмена выполнена.
    return true;
}

// Проверяет четыре направления через каждую занятую клетку на пять фишек подряд.
int Gomoku::winner() const {
    // Направления горизонтали, вертикали и обеих диагоналей.
    constexpr int directions[4][2]{{0,1},{1,0},{1,1},{1,-1}};
    // Перебираем исходную клетку каждого потенциального ряда.
    for (int row = 0; row < BoardSize; ++row) for (int col = 0; col < BoardSize; ++col) {
        const int player = at(row, col);
        // Пустая клетка не может быть началом выигрышной линии.
        if (player == Empty) continue;
        // Проверяем все четыре направления для фишки текущего игрока.
        for (const auto& direction : directions) {
            // Счётчик включает начальную клетку.
            int count = 1;
            // Смотрим следующие четыре клетки вдоль выбранного направления.
            for (int step = 1; step < 5; ++step)
                // Продолжаем ряд, пока следующая клетка принадлежит тому же игроку.
                if (at(row + direction[0] * step, col + direction[1] * step) == player) ++count;
                // Останавливаем счёт, как только ряд прервался или вышел за поле.
                else break;
            // Пять совпавших клеток подряд означают победу.
            if (count >= 5) return player;
        }
    }
    // Возвращаем -1, если ни в одном направлении победная линия не найдена.
    return -1;
}

// Проверяет, заполнены ли все клетки доски.
bool Gomoku::full() const {
    // Ищем хотя бы одну пустую клетку.
    for (const int cell : cells_) if (cell == Empty) return false;
    // Если пустых клеток нет, партия завершилась вничью при отсутствии победителя.
    return true;
}

// Переводит координату вида a1 или o15 во внутренние индексы доски.
std::optional<Move> parseMove(const std::string& text) {
    // Проверяем длину записи и требуем, чтобы первый символ был буквой столбца.
    if (text.size() < 2 || text.size() > 3 || !std::isalpha(static_cast<unsigned char>(text[0]))) return std::nullopt;
    // Нормализуем букву столбца в нижний регистр.
    const char columnChar = static_cast<char>(std::tolower(static_cast<unsigned char>(text[0])));
    // Преобразуем a–o в столбцы 0–14.
    const int column = columnChar - 'a';
    // Строку будем считать с нуля после разбора числа пользователя.
    int row = 0;
    // Считываем номер строки; нечисловой суффикс делает координату некорректной.
    try { row = std::stoi(text.substr(1)) - 1; } catch (...) { return std::nullopt; }
    // Проверяем, что обе координаты находятся в пределах 15×15.
    if (column < 0 || column >= BoardSize || row < 0 || row >= BoardSize) return std::nullopt;
    // Возвращаем проверенный ход в нулевой индексации.
    return Move{row, column};
}

// Форматирует внутренние координаты для сообщения пользователю.
std::string formatMove(Move move) {
    return std::string(1, static_cast<char>('a' + move.column)) + std::to_string(move.row + 1);
}

// Печатает всю доску с координатами строк и столбцов.
void printBoard(const Gomoku& game) {
    // Выводим буквенные подписи столбцов.
    std::cout << "   ";
    for (int col = 0; col < BoardSize; ++col) std::cout << static_cast<char>('a' + col) << ' ';
    std::cout << '\n';
    // Отрисовываем строки сверху вниз.
    for (int row = 0; row < BoardSize; ++row) {
        // Печатаем номер строки шириной в две позиции, чтобы выровнять 1–15.
        std::cout.width(2); std::cout << row + 1 << ' ';
        // Отображаем каждую клетку текущей строки.
        for (int col = 0; col < BoardSize; ++col) {
            // Получаем содержимое клетки с проверенными координатами.
            const int value = game.at(row, col);
            // X и O обозначают игроков, точка — пустое поле.
            std::cout << (value == 0 ? "X " : value == 1 ? "O " : ". ");
        }
        std::cout << '\n';
    }
}
