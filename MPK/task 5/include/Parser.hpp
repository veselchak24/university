#pragma once

#include "Lexer.hpp"

#include <stdexcept>

class SyntaxError : public std::runtime_error {
public:
    using std::runtime_error::runtime_error;
};

class Parser {
public:
    explicit Parser(Lexer lexer);
    void parseProgram();

private:
    Lexer lexer_;
    Token current_;

    void advance();
    bool accept(TokenKind kind);
    void expect(TokenKind kind);
    [[noreturn]] void fail(std::string_view expected) const;
    void parseStatementList(TokenKind terminator);
    void parseStatement();
    void parseBlock();
    void parseExpression();
    void parseTerm();
    void parseFactor();
};
