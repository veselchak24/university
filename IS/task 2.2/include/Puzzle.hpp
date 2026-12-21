#pragma once

#include <cstdint>
#include <optional>
#include <string>
#include <string_view>
#include <vector>

namespace fifteen {


using State = std::string;


enum class MoveDirection : std::uint8_t { Up, Left, Down, Right };


struct Move {
    MoveDirection direction{};
    State state;
};


struct PathStep {
    State state;
    MoveDirection direction{};
};


struct ParseResult {
    std::optional<State> state;
    std::string error;
};


const State& goalState() noexcept;


ParseResult parsePosition(std::string_view text);

int blankIndex(const State& state) noexcept;

int inversionCount(const State& state) noexcept;

bool isSolvable(const State& state) noexcept;

std::vector<Move> makeMoves(const State& state);

std::string directionName(MoveDirection direction);

}

