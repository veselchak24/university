#pragma once

#include "Lexer.hpp"

#include <string>

class Parser {
public:
    explicit Parser(Lexer& lexer);
    void parseProgram();

private:
    Lexer& lexer_;
    Token current_;

    void advance();
    void expect(TokenKind kind);
    [[noreturn]] void syntaxError(const std::string& message) const;
    void parseBlock();
    void parseStatementList();
    void parseStatement();
    void parseAssignment();
    void parseExpression();
    void parseTerm();
    void parseFactor();
};
