#include "Lexer.hpp"

#include <cctype>
#include <limits>
#include <stdexcept>
#include <unordered_map>
#include <utility>

Lexer::Lexer(std::string source) : cursor_(std::move(source)) {}

void Lexer::skipWhitespace() {
    while (std::isspace(static_cast<unsigned char>(cursor_.current()))) {
        cursor_.advance();
    }
}

Token Lexer::next() {
    skipWhitespace();
    const std::size_t tokenLine = cursor_.line();
    const std::size_t tokenColumn = cursor_.column();
    const char value = cursor_.current();

    if (value == '\0') {
        return {TokenKind::EndOfFile, "", 0, tokenLine, tokenColumn};
    }

    if (std::isalpha(static_cast<unsigned char>(value)) || value == '_') {
        std::string text;
        while (std::isalnum(static_cast<unsigned char>(cursor_.current())) || cursor_.current() == '_') {
            text += cursor_.advance();
        }
        static const std::unordered_map<std::string, TokenKind> keywords{
            {"begin", TokenKind::Begin}, {"end", TokenKind::End},
            {"cycle", TokenKind::Cycle}, {"while", TokenKind::While},
            {"do", TokenKind::Do}, {"for", TokenKind::For},
            {"to", TokenKind::To}, {"if", TokenKind::If},
            {"then", TokenKind::Then}, {"else", TokenKind::Else}
        };
        const auto keyword = keywords.find(text);
        const TokenKind kind = keyword == keywords.end() ? TokenKind::Identifier : keyword->second;
        return {kind, std::move(text), 0, tokenLine, tokenColumn};
    }

    if (std::isdigit(static_cast<unsigned char>(value))) {
        std::string text;
        while (std::isdigit(static_cast<unsigned char>(cursor_.current()))) {
            text += cursor_.advance();
        }
        try {
            const long long number = std::stoll(text);
            if (number > std::numeric_limits<int>::max()) {
                throw std::out_of_range("integer literal");
            }
            return {TokenKind::Integer, std::move(text), static_cast<int>(number), tokenLine, tokenColumn};
        } catch (const std::exception&) {
            throw std::runtime_error("line " + std::to_string(tokenLine) + ", column " +
                                     std::to_string(tokenColumn) + ": integer literal is out of range");
        }
    }

    cursor_.advance();
    switch (value) {
        case ';': return {TokenKind::Semicolon, ";", 0, tokenLine, tokenColumn};
        case '+': return {TokenKind::Plus, "+", 0, tokenLine, tokenColumn};
        case '-': return {TokenKind::Minus, "-", 0, tokenLine, tokenColumn};
        case '*': return {TokenKind::Multiply, "*", 0, tokenLine, tokenColumn};
        case '/': return {TokenKind::Divide, "/", 0, tokenLine, tokenColumn};
        case '(': return {TokenKind::LeftParenthesis, "(", 0, tokenLine, tokenColumn};
        case ')': return {TokenKind::RightParenthesis, ")", 0, tokenLine, tokenColumn};
        case ':':
            if (cursor_.current() == '=') {
                cursor_.advance();
                return {TokenKind::Assign, ":=", 0, tokenLine, tokenColumn};
            }
            break;
        default:
            break;
    }

    throw std::runtime_error("line " + std::to_string(tokenLine) + ", column " +
                             std::to_string(tokenColumn) + ": unexpected character '" + value + "'");
}

std::string_view tokenName(TokenKind kind) {
    switch (kind) {
        case TokenKind::EndOfFile: return "end of file";
        case TokenKind::Identifier: return "identifier";
        case TokenKind::Integer: return "integer";
        case TokenKind::Semicolon: return "';'";
        case TokenKind::Assign: return "':='";
        case TokenKind::Begin: return "'begin'";
        case TokenKind::End: return "'end'";
        case TokenKind::Cycle: return "'cycle'";
        case TokenKind::While: return "'while'";
        case TokenKind::Do: return "'do'";
        case TokenKind::For: return "'for'";
        case TokenKind::To: return "'to'";
        case TokenKind::If: return "'if'";
        case TokenKind::Then: return "'then'";
        case TokenKind::Else: return "'else'";
        case TokenKind::Plus: return "'+'";
        case TokenKind::Minus: return "'-'";
        case TokenKind::Multiply: return "'*'";
        case TokenKind::Divide: return "'/'";
        case TokenKind::LeftParenthesis: return "'('";
        case TokenKind::RightParenthesis: return "')'";
    }
    return "unknown token";
}
