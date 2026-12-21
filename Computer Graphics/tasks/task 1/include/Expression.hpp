#pragma once

#include "Types.hpp"
#include <optional>
#include <string_view>

namespace computer_graphics {
std::optional<PlotFunction> compileFunctionExpression(std::string_view expression);
}
