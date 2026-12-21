#pragma once

#include "SourceCursor.hpp"

#include <cstddef>
#include <string>
#include <string_view>

enum class TokenKind {
    EndOfFile,
    Identifier,
    Integer,
    Semicolon,
    Assign,
    Begin,
    End,
    Cycle,
    While,
    Do,
    For,
    To,
    If,
    Then,
    Else,
    Plus,
    Minus,
    Multiply,
    Divide,
    LeftParenthesis,
    RightParenthesis
};

struct Token {
    TokenKind kind;
    std::string text;
    int value = 0;
    std::size_t line = 1;
    std::size_t column = 1;
};

class Lexer {
public:
    explicit Lexer(std::string source);
    Token next();

private:
    mpk::source::SourceCursor cursor_;
    void skipWhitespace();
};

std::string_view tokenName(TokenKind kind);
