#include "Parser.hpp"

#include <limits>
#include <stdexcept>
#include <string>

Parser::Parser(std::vector<Token> tokens) : tokens_(std::move(tokens)) {}

const Token& Parser::current() const {
    return tokens_[position_];
}

bool Parser::match(TokenKind kind) {
    if (current().kind != kind) return false;
    ++position_;
    return true;
}

Token Parser::expect(TokenKind kind, std::string_view message) {
    if (current().kind != kind) {
        throw std::runtime_error(std::string(message) + " в позиции " + std::to_string(current().row) + ":" + std::to_string(current().column) + ", получен токен '" + current().text + "'");
    }
    return tokens_[position_++];
}

Statement Parser::parseProgram() {
    auto program = parseBlock();
    expect(TokenKind::End, "После блока программы ожидался конец файла");
    return program;
}

Statement Parser::parseStatement() {
    switch (current().kind) {
        case TokenKind::Begin: return parseBlock();
        case TokenKind::While: return parseWhile();
        case TokenKind::Repeat: return parseRepeat();
        case TokenKind::For: return parseFor();
        case TokenKind::If: return parseIf();
        case TokenKind::Write: return parseWrite();
        case TokenKind::Var: return parseVariableDefinition();
        case TokenKind::Identifier: return parseAssignment();
        case TokenKind::Cycle: {
            ++position_;
            auto count = parseExpression();
            auto body = parseStatement();
            return std::make_unique<CycleNode>(std::move(count), std::move(body));
        }
        default: throw std::runtime_error("Ожидался оператор в позиции " + std::to_string(current().row) + ":" + std::to_string(current().column));
    }
}

Statement Parser::parseBlock() {
    expect(TokenKind::Begin, "Ожидалось begin");
    auto block = std::make_unique<BlockNode>();
    block->statements = parseStatementList(TokenKind::EndBlock);
    expect(TokenKind::EndBlock, "Ожидалось end");
    return block;
}

std::vector<Statement> Parser::parseStatementList(TokenKind terminator) {
    std::vector<Statement> statements;
    statements.push_back(parseStatement());
    while (match(TokenKind::Semicolon)) {
        if (current().kind == terminator) {
            throw std::runtime_error("После ';' ожидался оператор в позиции " + std::to_string(current().row) + ":" + std::to_string(current().column));
        }
        statements.push_back(parseStatement());
    }
    if (current().kind != terminator) {
        throw std::runtime_error("Ожидался разделитель ';' или завершающий токен в позиции " + std::to_string(current().row) + ":" + std::to_string(current().column));
    }
    return statements;
}

Statement Parser::parseWhile() {
    expect(TokenKind::While, "Ожидалось while");
    auto condition = parseExpression();
    expect(TokenKind::Do, "Ожидалось do после условия while");
    return std::make_unique<WhileNode>(std::move(condition), parseStatement());
}

Statement Parser::parseRepeat() {
    expect(TokenKind::Repeat, "Ожидалось repeat");
    auto statements = parseStatementList(TokenKind::Until);
    expect(TokenKind::Until, "Ожидалось until после тела repeat");
    return std::make_unique<RepeatNode>(std::move(statements), parseExpression());
}

Statement Parser::parseFor() {
    expect(TokenKind::For, "Ожидалось for");
    const auto id = expect(TokenKind::Identifier, "Ожидался идентификатор после for").text;
    expect(TokenKind::Assign, "Ожидалось := после переменной цикла");
    auto from = parseExpression();
    expect(TokenKind::To, "Ожидалось to после начального значения");
    auto to = parseExpression();
    expect(TokenKind::Do, "Ожидалось do после конечного значения");
    return std::make_unique<ForNode>(id, std::move(from), std::move(to), parseStatement());
}

Statement Parser::parseIf() {
    expect(TokenKind::If, "Ожидалось if");
    auto condition = parseExpression();
    expect(TokenKind::Then, "Ожидалось then после условия if");
    auto thenBranch = parseStatement();
    Statement elseBranch;
    if (match(TokenKind::Else)) elseBranch = parseStatement();
    return std::make_unique<IfNode>(std::move(condition), std::move(thenBranch), std::move(elseBranch));
}

Statement Parser::parseWrite() {
    expect(TokenKind::Write, "Ожидалось write");
    expect(TokenKind::LeftParen, "Ожидалась '(' после write");
    auto expression = parseExpression();
    expect(TokenKind::RightParen, "Ожидалась ')' после выражения write");
    return std::make_unique<WriteNode>(std::move(expression));
}

Statement Parser::parseVariableDefinition() {
    expect(TokenKind::Var, "Ожидалось var");
    std::vector<std::string> names;
    names.push_back(expect(TokenKind::Identifier, "Ожидался идентификатор после var").text);
    while (match(TokenKind::Comma)) {
        names.push_back(expect(TokenKind::Identifier, "Ожидался идентификатор после ','").text);
    }
    return std::make_unique<VarDefNode>(std::move(names));
}

Statement Parser::parseAssignment() {
    const auto id = expect(TokenKind::Identifier, "Ожидался идентификатор").text;
    expect(TokenKind::Assign, "Ожидалось := после идентификатора");
    return std::make_unique<AssignNode>(id, parseExpression());
}

Expr Parser::parseExpression() {
    return parseAdditive();
}

Expr Parser::parseAdditive() {
    auto expression = parseMultiplicative();
    while (current().kind == TokenKind::Plus || current().kind == TokenKind::Minus) {
        const char operation = current().kind == TokenKind::Plus ? '+' : '-';
        ++position_;
        expression = std::make_unique<BinaryNode>(std::move(expression), parseMultiplicative(), operation);
    }
    return expression;
}

Expr Parser::parseMultiplicative() {
    auto expression = parseUnary();
    while (current().kind == TokenKind::Star || current().kind == TokenKind::Slash || current().kind == TokenKind::Div || current().kind == TokenKind::Mod) {
        const auto kind = current().kind;
        const char operation = kind == TokenKind::Star ? '*' : kind == TokenKind::Slash ? '/' : kind == TokenKind::Div ? 'd' : 'm';
        ++position_;
        expression = std::make_unique<BinaryNode>(std::move(expression), parseUnary(), operation);
    }
    return expression;
}

Expr Parser::parseUnary() {
    if (match(TokenKind::Plus)) return parseUnary();
    if (match(TokenKind::Minus)) return std::make_unique<UnaryNode>('-', parseUnary());
    return parsePrimary();
}

Expr Parser::parsePrimary() {
    if (current().kind == TokenKind::Identifier) return std::make_unique<IdNode>(tokens_[position_++].text);
    if (current().kind == TokenKind::Number) {
        const auto token = tokens_[position_++];
        try {
            const auto value = std::stoll(token.text);
            if (value > std::numeric_limits<int>::max()) throw std::out_of_range("integer");
            return std::make_unique<IntNumNode>(static_cast<int>(value));
        } catch (const std::exception&) {
            throw std::runtime_error("Целое число вне диапазона int в позиции " + std::to_string(token.row) + ":" + std::to_string(token.column));
        }
    }
    if (match(TokenKind::LeftParen)) {
        auto expression = parseExpression();
        expect(TokenKind::RightParen, "Ожидалась закрывающая скобка");
        return expression;
    }
    throw std::runtime_error("Ожидалось выражение в позиции " + std::to_string(current().row) + ":" + std::to_string(current().column));
}
