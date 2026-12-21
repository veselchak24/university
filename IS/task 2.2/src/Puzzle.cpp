#include "Puzzle.hpp"

#include <array>

namespace fifteen {
namespace {


int hexValue(char character) noexcept {
    if (character >= '0' && character <= '9') {
        return character - '0';
    }
    if (character >= 'A' && character <= 'F') {
        return character - 'A' + 10;
    }
    if (character >= 'a' && character <= 'f') {
        return character - 'a' + 10;
    }
    return -1;
}


char hexDigit(int value) noexcept {
    return value < 10 ? static_cast<char>('0' + value)
                      : static_cast<char>('A' + value - 10);
}

}


const State& goalState() noexcept {
    static const State goal = "123456789ABCDEF0";
    return goal;
}


ParseResult parsePosition(std::string_view text) {

    ParseResult result;

    if (text.size() != 16) {
        result.error = "Позиция должна содержать ровно 16 шестнадцатеричных символов.";
        return result;
    }


    std::array<bool, 16> used{};

    State state;
    state.reserve(16);


    for (char character : text) {
        const int value = hexValue(character);

        if (value < 0) {
            result.error = "Позиция содержит недопустимый символ: '" +
                           std::string(1, character) + "'.";
            return result;
        }

        if (used[static_cast<std::size_t>(value)]) {
            result.error = "Позиция содержит повторяющуюся плитку.";
            return result;
        }

        used[static_cast<std::size_t>(value)] = true;

        state.push_back(hexDigit(value));
    }

    result.state = state;
    return result;
}


int blankIndex(const State& state) noexcept {
    const std::size_t position = state.find('0');
    return position == State::npos ? -1 : static_cast<int>(position);
}


int inversionCount(const State& state) noexcept {
    int inversions = 0;

    for (int first = 0; first < 16; ++first) {
        if (state[first] == '0') {
            continue;
        }

        for (int second = first + 1; second < 16; ++second) {

            if (state[second] != '0' && state[first] > state[second]) {
                ++inversions;
            }
        }
    }

    return inversions;
}


bool isSolvable(const State& state) noexcept {

    const int blank = blankIndex(state);
    if (blank < 0) {
        return false;
    }

    const int rowFromBottom = 4 - blank / 4;

    return (inversionCount(state) + rowFromBottom) % 2 == 1;
}


std::vector<Move> makeMoves(const State& state) {
    const int blank = blankIndex(state);
    if (blank < 0) {
        return {};
    }

    const int row = blank / 4;
    const int column = blank % 4;

    std::vector<Move> moves;
    moves.reserve(4);

    const auto add = [&](MoveDirection direction, int neighbor) {

        State next = state;

        std::swap(next[blank], next[neighbor]);

        moves.push_back({direction, next});
    };


    if (row > 0) {
        add(MoveDirection::Up, blank - 4);
    }
    if (column > 0) {
        add(MoveDirection::Left, blank - 1);
    }
    if (row < 3) {
        add(MoveDirection::Down, blank + 4);
    }
    if (column < 3) {
        add(MoveDirection::Right, blank + 1);
    }


    return moves;
}


std::string directionName(MoveDirection direction) {

    switch (direction) {
    case MoveDirection::Up:
        return "вверх";
    case MoveDirection::Left:
        return "влево";
    case MoveDirection::Down:
        return "вниз";
    case MoveDirection::Right:
        return "вправо";
    }
    return "неизвестное направление";
}

}

