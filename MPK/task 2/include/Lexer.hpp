#pragma once

#include "SourceCursor.hpp"

#include <cstddef>
#include <stdexcept>
#include <string>
#include <string_view>

enum class Tok {
    EOF_TOKEN,
    ID,
    INUM,
    COLON,
    SEMICOLON,
    COMMA,
    ASSIGN,
    PLUS,
    MINUS,
    MULTIPLY,
    DIVIDE,
    DIV,
    MOD,
    AND,
    OR,
    NOT,
    PLUS_ASSIGN,
    MINUS_ASSIGN,
    MULTIPLY_ASSIGN,
    DIVIDE_ASSIGN,
    GREATER,
    LESS,
    GREATER_EQUAL,
    LESS_EQUAL,
    EQUAL,
    NOT_EQUAL,
    BEGIN,
    END,
    CYCLE
};

struct Token {
    Tok kind = Tok::EOF_TOKEN;
    std::string text;
    int value = 0;
    int row = 1;
    int col = 1;
};

class LexerException : public std::runtime_error {
public:
    using std::runtime_error::runtime_error;
};

class Lexer {
public:
    explicit Lexer(std::string input);

    Token next();

private:
    mpk::source::SourceCursor cursor_;
    void skipTrivia();
    Token makeToken(Tok kind, int row, int col, std::size_t start);
    [[noreturn]] void fail(int row, int col, std::string_view message) const;
};

std::string_view tokName(Tok kind);
std::string tokenToString(const Token& token);
