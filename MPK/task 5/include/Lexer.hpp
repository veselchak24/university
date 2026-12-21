#pragma once

#include "SourceCursor.hpp"

#include <cstddef>
#include <stdexcept>
#include <string>
#include <string_view>

enum class TokenKind {
    EndOfFile,
    Identifier,
    Integer,
    RealNumber,
    Begin,
    End,
    Cycle,
    While,
    Do,
    Repeat,
    Until,
    For,
    To,
    Write,
    If,
    Then,
    Else,
    Var,
    Assign,
    Semicolon,
    Comma,
    Plus,
    Minus,
    Multiply,
    Divide,
    LeftParen,
    RightParen
};

struct Token {
    TokenKind kind;
    std::string text;
    std::size_t row;
    std::size_t column;
};

class LexicalError : public std::runtime_error {
public:
    using std::runtime_error::runtime_error;
};

class Lexer {
public:
    explicit Lexer(std::string source);
    Token next();

private:
    mpk::source::SourceCursor cursor_;
    void skipWhitespace();
    Token makeToken(TokenKind kind, std::size_t row, std::size_t column, std::size_t start) const;
};

std::string_view tokenName(TokenKind kind);
