#include "Expression.hpp"

#include <charconv>
#include <cctype>
#include <cmath>
#include <numbers>
#include <string>
#include <utility>

namespace computer_graphics {
namespace {

using Function = PlotFunction;

Function makeBinaryOperation(Function left, Function right, char operation) {
    return [left = std::move(left), right = std::move(right), operation](double x) {
        const double first = left(x);
        const double second = right(x);

        switch (operation) {
        case '+': return first + second;
        case '-': return first - second;
        case '*': return first * second;
        case '/': return first / second;
        case '^': return std::pow(first, second);
        default: return 0.0;
        }
    };
}

Function makeUnaryFunction(const std::string& name, Function argument) {
    return [name, argument = std::move(argument)](double x) {
        const double value = argument(x);

        if (name == "sin") return std::sin(value);
        if (name == "cos") return std::cos(value);
        if (name == "tan") return std::tan(value);
        if (name == "sqrt") return std::sqrt(value);
        if (name == "abs") return std::abs(value);
        if (name == "ln" || name == "log") return std::log(value);
        if (name == "exp") return std::exp(value);
        return 0.0;
    };
}

class Parser {
public:
    explicit Parser(std::string_view input) : input_(input) {}

    std::optional<Function> parse() {
        auto result = parseExpression();
        skipSpaces();
        return position_ == input_.size() ? result : std::nullopt;
    }

private:
    std::string_view input_;
    std::size_t position_ = 0;

    void skipSpaces() {
        while (position_ < input_.size() &&
               std::isspace(static_cast<unsigned char>(input_[position_]))) {
            ++position_;
        }
    }

    bool take(char expected) {
        skipSpaces();
        if (position_ == input_.size() || input_[position_] != expected) {
            return false;
        }
        ++position_;
        return true;
    }

    bool startsPrimary() {
        skipSpaces();
        if (position_ == input_.size()) {
            return false;
        }

        const unsigned char character = static_cast<unsigned char>(input_[position_]);
        return std::isalpha(character) || std::isdigit(character) || input_[position_] == '(';
    }

    std::optional<Function> parseExpression() {
        auto result = parseTerm();
        if (!result) return std::nullopt;

        while (true) {
            skipSpaces();
            if (position_ == input_.size()) return result;

            const char operation = input_[position_];
            switch (operation) {
            case '+':
            case '-':
                ++position_;
                break;
            default:
                return result;
            }

            auto right = parseTerm();
            if (!right) return std::nullopt;
            result = makeBinaryOperation(*result, *right, operation);
        }
    }

    std::optional<Function> parseTerm() {
        auto result = parseUnary();
        if (!result) return std::nullopt;

        while (true) {
            skipSpaces();
            if (position_ == input_.size()) return result;

            char operation;
            switch (input_[position_]) {
            case '*':
            case '/':
                operation = input_[position_++];
                break;
            case '(':
                operation = '*';
                break;
            default:
                if (!startsPrimary()) return result;
                operation = '*';
                break;
            }

            auto right = parseUnary();
            if (!right) return std::nullopt;
            result = makeBinaryOperation(*result, *right, operation);
        }
    }

    std::optional<Function> parseUnary() {
        if (take('+')) return parseUnary();

        if (take('-')) {
            auto argument = parseUnary();
            if (!argument) return std::nullopt;
            return Function([argument = *argument](double x) { return -argument(x); });
        }

        auto result = parsePrimary();
        if (!result) return std::nullopt;

        if (take('^')) {
            auto exponent = parseUnary();
            if (!exponent) return std::nullopt;
            return makeBinaryOperation(*result, *exponent, '^');
        }
        return result;
    }

    std::optional<Function> parsePrimary() {
        skipSpaces();

        if (take('(')) {
            auto result = parseExpression();
            if (!result || !take(')')) return std::nullopt;
            return result;
        }

        if (position_ < input_.size() &&
            (std::isdigit(static_cast<unsigned char>(input_[position_])) || input_[position_] == '.')) {
            double number;
            const auto [end, error] = std::from_chars(
                input_.data() + position_, input_.data() + input_.size(), number);
            if (error != std::errc{}) return std::nullopt;

            position_ = static_cast<std::size_t>(end - input_.data());
            return Function([number](double) { return number; });
        }

        if (position_ == input_.size() ||
            !std::isalpha(static_cast<unsigned char>(input_[position_]))) {
            return std::nullopt;
        }

        const std::size_t nameStart = position_;
        while (position_ < input_.size() &&
               std::isalpha(static_cast<unsigned char>(input_[position_]))) {
            ++position_;
        }

        std::string name(input_.substr(nameStart, position_ - nameStart));
        for (char& character : name) {
            character = static_cast<char>(std::tolower(static_cast<unsigned char>(character)));
        }

        if (name == "x") return Function([](double x) { return x; });
        if (name == "pi") return Function([](double) { return std::numbers::pi; });
        if (name == "e") return Function([](double) { return std::numbers::e; });

        if (!take('(')) return std::nullopt;
        auto argument = parseExpression();
        if (!argument || !take(')')) return std::nullopt;
        if (name != "sin" && name != "cos" && name != "tan" && name != "sqrt" &&
            name != "abs" && name != "ln" && name != "log" && name != "exp") {
            return std::nullopt;
        }
        return makeUnaryFunction(name, *argument);
    }
};

} // namespace

std::optional<PlotFunction> compileFunctionExpression(std::string_view expression) {
    return Parser(expression).parse();
}

} // namespace computer_graphics
