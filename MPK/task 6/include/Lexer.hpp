#pragma once

#include "SourceCursor.hpp"

#include <string>
#include <string_view>
#include <vector>

enum class TokenKind {
    End, Identifier, Number,
    Begin, EndBlock, Cycle, While, Do, Repeat, Until, For, To, If, Then, Else, Write, Var,
    Assign, Semicolon, Comma, LeftParen, RightParen,
    Plus, Minus, Star, Slash, Div, Mod
};

struct Token {
    TokenKind kind;
    std::string text;
    int row;
    int column;
};

class Lexer {
public:
    explicit Lexer(std::string_view input);
    std::vector<Token> tokenize();

private:
    void skipWhitespace();
    Token scanIdentifierOrKeyword();
    Token scanNumber();
    Token make(TokenKind kind, std::string text, int row, int column) const;

    mpk::source::SourceCursor cursor_;
};

std::string_view tokenName(TokenKind kind);
