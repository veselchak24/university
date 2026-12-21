#include "Search.hpp"

#include <algorithm>
#include <cctype>

namespace state_search {

std::optional<Operation> parseOperationToken(const std::string& token) {
    std::string text;
    for (unsigned char ch : token) {
        if (!std::isspace(ch) && ch != ',') text += static_cast<char>(std::tolower(ch));
    }
    if (text == "+3" || text == "add3") return Operation::Add3;
    if (text == "*2" || text == "x2" || text == "mul2") return Operation::Multiply2;
    if (text == "-2" || text == "sub2") return Operation::Subtract2;
    return std::nullopt;
}

}


