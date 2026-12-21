#include "Parser.hpp"

#include <string>
#include <utility>

Parser::Parser(Lexer lexer) : lexer_(std::move(lexer)), current_(lexer_.next()) {}

void Parser::advance() {
    current_ = lexer_.next();
}

bool Parser::accept(TokenKind kind) {
    if (current_.kind != kind) {
        return false;
    }
    advance();
    return true;
}

void Parser::expect(TokenKind kind) {
    if (current_.kind != kind) {
        fail(tokenName(kind));
    }
    advance();
}

[[noreturn]] void Parser::fail(std::string_view expected) const {
    const std::string encountered = current_.kind == TokenKind::RealNumber
        ? "RNUM '" + current_.text + "'"
        : current_.text.empty()
            ? std::string(tokenName(current_.kind))
            : "'" + current_.text + "'";
    throw SyntaxError("(" + std::to_string(current_.row) + "," + std::to_string(current_.column) +"): встречено " + encountered + ", ожидалось " + std::string(expected));
}

void Parser::parseProgram() {
    parseBlock();
    expect(TokenKind::EndOfFile);
}

void Parser::parseStatementList(TokenKind terminator) {
    if (current_.kind == terminator) {
        fail("оператор");
    }
    parseStatement();
    while (accept(TokenKind::Semicolon)) {
        if (current_.kind == terminator) {
            fail("оператор после ';'");
        }
        parseStatement();
    }
}

void Parser::parseStatement() {
    switch (current_.kind) {
        case TokenKind::Identifier:
            advance();
            expect(TokenKind::Assign);
            parseExpression();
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
        case TokenKind::Repeat:
            advance();
            parseStatementList(TokenKind::Until);
            expect(TokenKind::Until);
            parseExpression();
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
        case TokenKind::Write:
            advance();
            expect(TokenKind::LeftParen);
            parseExpression();
            expect(TokenKind::RightParen);
            return;
        case TokenKind::If:
            advance();
            parseExpression();
            expect(TokenKind::Then);
            parseStatement();
            if (accept(TokenKind::Else)) {
                parseStatement();
            }
            return;
        case TokenKind::Var:
            advance();
            expect(TokenKind::Identifier);
            while (accept(TokenKind::Comma)) {
                expect(TokenKind::Identifier);
            }
            return;
        default:
            fail("оператор");
    }
}

void Parser::parseBlock() {
    expect(TokenKind::Begin);
    parseStatementList(TokenKind::End);
    expect(TokenKind::End);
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
    if (accept(TokenKind::Identifier) || accept(TokenKind::Integer)) {
        return;
    }
    if (accept(TokenKind::LeftParen)) {
        parseExpression();
        expect(TokenKind::RightParen);
        return;
    }
    fail("идентификатор, целое число или выражение в скобках");
}
