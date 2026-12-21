#pragma once

#include "Ast.hpp"
#include "Lexer.hpp"

#include <vector>

class Parser {
public:
    explicit Parser(std::vector<Token> tokens);
    Statement parseProgram();

private:
    const Token& current() const;
    bool match(TokenKind kind);
    Token expect(TokenKind kind, std::string_view message);
    Statement parseStatement();
    Statement parseBlock();
    Statement parseWhile();
    Statement parseRepeat();
    Statement parseFor();
    Statement parseIf();
    Statement parseWrite();
    Statement parseVariableDefinition();
    Statement parseAssignment();
    std::vector<Statement> parseStatementList(TokenKind terminator);
    Expr parseExpression();
    Expr parseAdditive();
    Expr parseMultiplicative();
    Expr parseUnary();
    Expr parsePrimary();

    std::vector<Token> tokens_;
    std::size_t position_ = 0;
};
