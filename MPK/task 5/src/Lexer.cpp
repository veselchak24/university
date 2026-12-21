#include "Lexer.hpp"

#include <cctype>
#include <utility>
#include <stdexcept>
#include <unordered_map>

namespace {

char lowercase(char value) {
    return static_cast<char>(std::tolower(static_cast<unsigned char>(value)));
}

bool isIdentifierStart(char value) {
    const auto byte = static_cast<unsigned char>(value);
    return std::isalpha(byte) != 0 || value == '_';
}

bool isIdentifierPart(char value) {
    const auto byte = static_cast<unsigned char>(value);
    return std::isalnum(byte) != 0 || value == '_';
}

}

Lexer::Lexer(std::string source) : cursor_(std::move(source)) {}

void Lexer::skipWhitespace() {
    while (std::isspace(static_cast<unsigned char>(cursor_.current())) != 0) {
        cursor_.advance();
    }
}

Token Lexer::makeToken(TokenKind kind, std::size_t row, std::size_t column, std::size_t start) const {
    return {kind, cursor_.textFrom(start), row, column};
}

Token Lexer::next() {
    skipWhitespace();
    const auto tokenRow = cursor_.line();
    const auto tokenColumn = cursor_.column();
    const auto start = cursor_.position();
    const char value = cursor_.current();

    if (value == '\0') {
        return {TokenKind::EndOfFile, "", tokenRow, tokenColumn};
    }

    if (isIdentifierStart(value)) {
        while (isIdentifierPart(cursor_.current())) {
            cursor_.advance();
        }
        auto token = makeToken(TokenKind::Identifier, tokenRow, tokenColumn, start);
        std::string normalized = token.text;
        for (char& ch : normalized) {
            ch = lowercase(ch);
        }
        static const std::unordered_map<std::string, TokenKind> keywords{
            {"begin", TokenKind::Begin}, {"end", TokenKind::End}, {"cycle", TokenKind::Cycle},
            {"while", TokenKind::While}, {"do", TokenKind::Do}, {"repeat", TokenKind::Repeat},
            {"until", TokenKind::Until}, {"for", TokenKind::For}, {"to", TokenKind::To},
            {"write", TokenKind::Write}, {"if", TokenKind::If}, {"then", TokenKind::Then},
            {"else", TokenKind::Else}, {"var", TokenKind::Var}
        };
        if (const auto found = keywords.find(normalized); found != keywords.end()) {
            token.kind = found->second;
        }
        return token;
    }

    if (std::isdigit(static_cast<unsigned char>(value)) != 0) {
        while (std::isdigit(static_cast<unsigned char>(cursor_.current())) != 0) {
            cursor_.advance();
        }
        if (cursor_.current() == '.' && std::isdigit(static_cast<unsigned char>(cursor_.peek())) != 0) {
            cursor_.advance();
            while (std::isdigit(static_cast<unsigned char>(cursor_.current())) != 0) {
                cursor_.advance();
            }
            return makeToken(TokenKind::RealNumber, tokenRow, tokenColumn, start);
        }
        return makeToken(TokenKind::Integer, tokenRow, tokenColumn, start);
    }

    cursor_.advance();
    switch (value) {
        case ':':
            if (cursor_.current() == '=') {
                cursor_.advance();
                return makeToken(TokenKind::Assign, tokenRow, tokenColumn, start);
            }
            break;
        case ';': return makeToken(TokenKind::Semicolon, tokenRow, tokenColumn, start);
        case ',': return makeToken(TokenKind::Comma, tokenRow, tokenColumn, start);
        case '+': return makeToken(TokenKind::Plus, tokenRow, tokenColumn, start);
        case '-': return makeToken(TokenKind::Minus, tokenRow, tokenColumn, start);
        case '*': return makeToken(TokenKind::Multiply, tokenRow, tokenColumn, start);
        case '/': return makeToken(TokenKind::Divide, tokenRow, tokenColumn, start);
        case '(': return makeToken(TokenKind::LeftParen, tokenRow, tokenColumn, start);
        case ')': return makeToken(TokenKind::RightParen, tokenRow, tokenColumn, start);
    }

    throw LexicalError("(" + std::to_string(tokenRow) + "," + std::to_string(tokenColumn) +"): неизвестный символ '" + value + "'");
}

std::string_view tokenName(TokenKind kind) {
    switch (kind) {
        case TokenKind::EndOfFile: return "конец файла";
        case TokenKind::Identifier: return "идентификатор";
        case TokenKind::Integer: return "целое число";
        case TokenKind::RealNumber: return "RNUM";
        case TokenKind::Begin: return "begin";
        case TokenKind::End: return "end";
        case TokenKind::Cycle: return "cycle";
        case TokenKind::While: return "while";
        case TokenKind::Do: return "do";
        case TokenKind::Repeat: return "repeat";
        case TokenKind::Until: return "until";
        case TokenKind::For: return "for";
        case TokenKind::To: return "to";
        case TokenKind::Write: return "write";
        case TokenKind::If: return "if";
        case TokenKind::Then: return "then";
        case TokenKind::Else: return "else";
        case TokenKind::Var: return "var";
        case TokenKind::Assign: return ":=";
        case TokenKind::Semicolon: return ";";
        case TokenKind::Comma: return ",";
        case TokenKind::Plus: return "+";
        case TokenKind::Minus: return "-";
        case TokenKind::Multiply: return "*";
        case TokenKind::Divide: return "/";
        case TokenKind::LeftParen: return "(";
        case TokenKind::RightParen: return ")";
    }
    return "неизвестная лексема";
}
