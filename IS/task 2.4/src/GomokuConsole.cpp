#include "GomokuConsole.hpp"

#include "Gomoku.hpp"
#include "GomokuAI.hpp"

#include <iostream>
#include <string>

namespace {
void showAfterMove(const Gomoku& game, const std::string& actor, Move move) {
    std::cout << actor << " ходит " << formatMove(move) << '\n';
    printBoard(game);
}

int finishCode(const Gomoku& game, int myColor) {
    const int winner = game.winner();
    if (winner == myColor) return 0;
    if (winner == 1 - myColor) return 3;
    if (game.full()) return 4;
    return -1;
}

bool makeBotMove(Gomoku& game, int color, const GomokuAI& ai, bool protocol) {
    const Move move = ai.chooseMove(game, color);
    if (!game.place(move, color)) return false;
    if (protocol) std::cerr << formatMove(move) << std::endl;
    showAfterMove(game, "Бот", move);
    return true;
}
}

int runHumanGame() {
    Gomoku game;
    GomokuAI ai;
    constexpr int human = 0;
    constexpr int bot = 1;
    std::cout << "Гомоку 15x15. Человек — X (чёрные), бот — O (белые). Ход: a1–o15, отмена: u1.\n";
    printBoard(game);
    int turn = human;
    std::string input;
    while (true) {
        std::cout << "Ваш ход: ";
        if (!std::getline(std::cin, input)) return 0;
        if (input == "u1" || input == "U1") {
            if (!game.undoLast()) { std::cout << "Нет хода для отмены.\n"; continue; }
            turn = static_cast<int>(game.history().size() % 2);
            std::cout << "Последний ход отменён.\n";
            printBoard(game);
            continue;
        }
        if (game.winner() != -1 || game.full()) {
            std::cout << "Игра завершена; для продолжения отмените последний ход командой u1.\n";
            continue;
        }
        if (turn == bot) {
            if (!makeBotMove(game, bot, ai, false)) return 1;
            if (game.winner() == bot) { std::cout << "Бот победил. Введите u1, чтобы отменить последний ход.\n"; }
            if (game.full()) { std::cout << "Ничья. Введите u1, чтобы отменить последний ход.\n"; }
            turn = human;
        }
        const auto move = parseMove(input);
        if (!move || !game.place(*move, human)) { std::cout << "Недопустимый ход. Используйте свободную клетку, например h8.\n"; continue; }
        showAfterMove(game, "Вы", *move);
        if (game.winner() == human) { std::cout << "Победа! Введите u1, чтобы отменить последний ход.\n"; turn = bot; continue; }
        if (game.full()) { std::cout << "Ничья. Введите u1, чтобы отменить последний ход.\n"; turn = bot; continue; }
        turn = bot;
        if (!makeBotMove(game, bot, ai, false)) return 1;
        if (game.winner() == bot) { std::cout << "Бот победил. Введите u1, чтобы отменить последний ход.\n"; turn = human; continue; }
        if (game.full()) { std::cout << "Ничья. Введите u1, чтобы отменить последний ход.\n"; turn = human; continue; }
        turn = human;
    }
}

int runBotProtocol(int color) {
    Gomoku game;
    GomokuAI ai;
    std::string line;
    if (color == 0) {
        makeBotMove(game, color, ai, true);
        if (game.winner() == color) return 0;
    }
    while (std::getline(std::cin, line)) {
        if (line == "u1" || line == "U1") {
            (void)game.undoLast();
            std::cout << "Отмена u1\n";
            printBoard(game);
        } else {
            const auto move = parseMove(line);
            if (!move || !game.place(*move, 1 - color)) {
                std::cout << "Некорректный ход соперника: " << line << '\n';
                return 3;
            }
            showAfterMove(game, "Соперник", *move);
            const int result = finishCode(game, color);
            if (result != -1) return result;
        }
        if (game.history().size() % 2 == static_cast<std::size_t>(color)) {
            if (!makeBotMove(game, color, ai, true)) return 3;
            const int result = finishCode(game, color);
            if (result != -1) return result;
        }
    }
    return 0;
}

