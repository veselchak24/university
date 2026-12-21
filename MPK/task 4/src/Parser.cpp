#include "Parser.hpp"

#include <stdexcept>
#include <string>

Parser::Parser(Lexer& lexer) : lexer_(lexer), current_(lexer_.next()) {}

void Parser::advance() {
    current_ = lexer_.next();
}

void Parser::expect(TokenKind kind) {
    if (current_.kind != kind) {
        syntaxError("expected " + std::string(tokenName(kind)) + ", found " + std::string(tokenName(current_.kind)));
    }
    advance();
}

[[noreturn]] void Parser::syntaxError(const std::string& message) const {
    throw std::runtime_error("line " + std::to_string(current_.line) + ", column " +
                             std::to_string(current_.column) + ": " + message);
}

void Parser::parseProgram() {
    parseBlock();
    if (current_.kind != TokenKind::EndOfFile) {
        syntaxError("end of file expected");
    }
}

void Parser::parseBlock() {
    expect(TokenKind::Begin);
    parseStatementList();
    expect(TokenKind::End);
}

void Parser::parseStatementList() {
    parseStatement();
    while (current_.kind == TokenKind::Semicolon) {
        advance();
        parseStatement();
    }
}

void Parser::parseStatement() {
    switch (current_.kind) {
        case TokenKind::Identifier:
            parseAssignment();
            return;
        case TokenKind::Begin:
            parseBlock();
            return;
        case TokenKind::Cycle:
            advance();
            parseExpression();
            parseStatement();
            return;
        case TokenKind::While:
            advance();
            parseExpression();
            expect(TokenKind::Do);
            parseStatement();
            return;
        case TokenKind::For:
            advance();
            expect(TokenKind::Identifier);
            expect(TokenKind::Assign);
            parseExpression();
            expect(TokenKind::To);
            parseExpression();
            expect(TokenKind::Do);
            parseStatement();
            return;
        case TokenKind::If:
            advance();
            parseExpression();
            expect(TokenKind::Then);
            parseStatement();
            if (current_.kind == TokenKind::Else) {
                advance();
                parseStatement();
            }
            return;
        default:
            syntaxError("statement expected");
    }
}

void Parser::parseAssignment() {
    expect(TokenKind::Identifier);
    expect(TokenKind::Assign);
    parseExpression();
}

void Parser::parseExpression() {
    parseTerm();
    while (current_.kind == TokenKind::Plus || current_.kind == TokenKind::Minus) {
        advance();
        parseTerm();
    }
}

void Parser::parseTerm() {
    parseFactor();
    while (current_.kind == TokenKind::Multiply || current_.kind == TokenKind::Divide) {
        advance();
        parseFactor();
    }
}

void Parser::parseFactor() {
    if (current_.kind == TokenKind::Identifier || current_.kind == TokenKind::Integer) {
        advance();
        return;
    }
    if (current_.kind == TokenKind::LeftParenthesis) {
        advance();
        parseExpression();
        expect(TokenKind::RightParenthesis);
        return;
    }
    syntaxError("identifier, integer or parenthesized expression expected");
}
