#include "Lexer.hpp"

#include <cctype>
#include <utility>
#include <stdexcept>
#include <unordered_map>

namespace {
std::string lowercase(std::string value) {
    for (char& ch : value) {
        ch = static_cast<char>(std::tolower(static_cast<unsigned char>(ch)));
    }
    return value;
}
}

Lexer::Lexer(std::string_view input) : cursor_(std::string(input)) {}

void Lexer::skipWhitespace() {
    while (std::isspace(static_cast<unsigned char>(cursor_.current()))) {
        cursor_.advance();
    }
}

Token Lexer::make(TokenKind kind, std::string text, int row, int column) const {
    return {kind, std::move(text), row, column};
}

Token Lexer::scanIdentifierOrKeyword() {
    const auto startRow = static_cast<int>(cursor_.line());
    const auto startColumn = static_cast<int>(cursor_.column());
    std::string text;
    while (std::isalnum(static_cast<unsigned char>(cursor_.current())) || cursor_.current() == '_') {
        text += cursor_.advance();
    }
    static const std::unordered_map<std::string, TokenKind> keywords{
        {"begin", TokenKind::Begin}, {"end", TokenKind::EndBlock}, {"cycle", TokenKind::Cycle},
        {"while", TokenKind::While}, {"do", TokenKind::Do}, {"repeat", TokenKind::Repeat},
        {"until", TokenKind::Until}, {"for", TokenKind::For}, {"to", TokenKind::To},
        {"if", TokenKind::If}, {"then", TokenKind::Then}, {"else", TokenKind::Else},
        {"write", TokenKind::Write}, {"var", TokenKind::Var}, {"div", TokenKind::Div},
        {"mod", TokenKind::Mod}
    };
    const auto it = keywords.find(lowercase(text));
    return make(it == keywords.end() ? TokenKind::Identifier : it->second, std::move(text), startRow, startColumn);
}

Token Lexer::scanNumber() {
    const auto startRow = static_cast<int>(cursor_.line());
    const auto startColumn = static_cast<int>(cursor_.column());
    std::string text;
    while (std::isdigit(static_cast<unsigned char>(cursor_.current()))) {
        text += cursor_.advance();
    }
    return make(TokenKind::Number, std::move(text), startRow, startColumn);
}

std::vector<Token> Lexer::tokenize() {
    std::vector<Token> tokens;
    while (true) {
        skipWhitespace();
        const auto startRow = static_cast<int>(cursor_.line());
        const auto startColumn = static_cast<int>(cursor_.column());
        const char ch = cursor_.current();
        if (ch == '\0') {
            tokens.push_back(make(TokenKind::End, "", startRow, startColumn));
            return tokens;
        }
        if (std::isalpha(static_cast<unsigned char>(ch)) || ch == '_') {
            tokens.push_back(scanIdentifierOrKeyword());
            continue;
        }
        if (std::isdigit(static_cast<unsigned char>(ch))) {
            tokens.push_back(scanNumber());
            continue;
        }
        cursor_.advance();
        switch (ch) {
            case ':':
                if (cursor_.current() != '=') throw std::runtime_error("Ожидался '=' после ':' в позиции " + std::to_string(startRow) + ":" + std::to_string(startColumn));
                cursor_.advance();
                tokens.push_back(make(TokenKind::Assign, ":=", startRow, startColumn));
                break;
            case ';': tokens.push_back(make(TokenKind::Semicolon, ";", startRow, startColumn)); break;
            case ',': tokens.push_back(make(TokenKind::Comma, ",", startRow, startColumn)); break;
            case '(': tokens.push_back(make(TokenKind::LeftParen, "(", startRow, startColumn)); break;
            case ')': tokens.push_back(make(TokenKind::RightParen, ")", startRow, startColumn)); break;
            case '+': tokens.push_back(make(TokenKind::Plus, "+", startRow, startColumn)); break;
            case '-': tokens.push_back(make(TokenKind::Minus, "-", startRow, startColumn)); break;
            case '*': tokens.push_back(make(TokenKind::Star, "*", startRow, startColumn)); break;
            case '/': tokens.push_back(make(TokenKind::Slash, "/", startRow, startColumn)); break;
            default: throw std::runtime_error("Недопустимый символ '" + std::string(1, ch) + "' в позиции " + std::to_string(startRow) + ":" + std::to_string(startColumn));
        }
    }
}

std::string_view tokenName(TokenKind kind) {
    switch (kind) {
        case TokenKind::End: return "конец файла";
        case TokenKind::Identifier: return "идентификатор";
        case TokenKind::Number: return "число";
        case TokenKind::Begin: return "begin";
        case TokenKind::EndBlock: return "end";
        case TokenKind::Cycle: return "cycle";
        case TokenKind::While: return "while";
        case TokenKind::Do: return "do";
        case TokenKind::Repeat: return "repeat";
        case TokenKind::Until: return "until";
        case TokenKind::For: return "for";
        case TokenKind::To: return "to";
        case TokenKind::If: return "if";
        case TokenKind::Then: return "then";
        case TokenKind::Else: return "else";
        case TokenKind::Write: return "write";
        case TokenKind::Var: return "var";
        case TokenKind::Assign: return ":=";
        case TokenKind::Semicolon: return ";";
        case TokenKind::Comma: return ",";
        case TokenKind::LeftParen: return "(";
        case TokenKind::RightParen: return ")";
        case TokenKind::Plus: return "+";
        case TokenKind::Minus: return "-";
        case TokenKind::Star: return "*";
        case TokenKind::Slash: return "/";
        case TokenKind::Div: return "div";
        case TokenKind::Mod: return "mod";
    }
    return "токен";
}
