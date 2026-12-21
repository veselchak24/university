#include "Language.hpp"
#include "SourceCursor.hpp"

#include <cctype>
#include <sstream>
#include <stdexcept>
#include <utility>

namespace mpk {

IdentifierExpr::IdentifierExpr(std::string value) : name(std::move(value)) {}
void IdentifierExpr::accept(Visitor& visitor) { visitor.visit(*this); }

IntegerExpr::IntegerExpr(int number) : value(number) {}
void IntegerExpr::accept(Visitor& visitor) { visitor.visit(*this); }

BinaryExpr::BinaryExpr(char op, ExprPtr lhs, ExprPtr rhs)
    : operation(op), left(std::move(lhs)), right(std::move(rhs)) {}
void BinaryExpr::accept(Visitor& visitor) { visitor.visit(*this); }

AssignStmt::AssignStmt(std::string variable, ExprPtr value)
    : target(std::move(variable)), expression(std::move(value)) {}
void AssignStmt::accept(Visitor& visitor) { visitor.visit(*this); }

CycleStmt::CycleStmt(ExprPtr iterations, StmtPtr statement)
    : count(std::move(iterations)), body(std::move(statement)) {}
void CycleStmt::accept(Visitor& visitor) { visitor.visit(*this); }

IfStmt::IfStmt(ExprPtr test, StmtPtr whenTrue, StmtPtr whenFalse)
    : condition(std::move(test)), thenBranch(std::move(whenTrue)), elseBranch(std::move(whenFalse)) {}
void IfStmt::accept(Visitor& visitor) { visitor.visit(*this); }

void BlockStmt::accept(Visitor& visitor) { visitor.visit(*this); }

WriteStmt::WriteStmt(ExprPtr value) : expression(std::move(value)) {}
void WriteStmt::accept(Visitor& visitor) { visitor.visit(*this); }

VarDeclStmt::VarDeclStmt(std::vector<std::string> variables) : names(std::move(variables)) {}
void VarDeclStmt::accept(Visitor& visitor) { visitor.visit(*this); }

void EmptyStmt::accept(Visitor& visitor) { visitor.visit(*this); }

void Visitor::visit(IdentifierExpr&) {}
void Visitor::visit(IntegerExpr&) {}
void Visitor::visit(BinaryExpr&) {}
void Visitor::visit(AssignStmt&) {}
void Visitor::visit(CycleStmt&) {}
void Visitor::visit(IfStmt&) {}
void Visitor::visit(BlockStmt&) {}
void Visitor::visit(WriteStmt&) {}
void Visitor::visit(VarDeclStmt&) {}
void Visitor::visit(EmptyStmt&) {}

void AutoVisitor::visit(BinaryExpr& node) {
    node.left->accept(*this);
    node.right->accept(*this);
}
void AutoVisitor::visit(AssignStmt& node) { node.expression->accept(*this); }
void AutoVisitor::visit(CycleStmt& node) {
    node.count->accept(*this);
    node.body->accept(*this);
}
void AutoVisitor::visit(IfStmt& node) {
    node.condition->accept(*this);
    node.thenBranch->accept(*this);
    if (node.elseBranch) node.elseBranch->accept(*this);
}
void AutoVisitor::visit(BlockStmt& node) {
    for (auto& statement : node.statements) statement->accept(*this);
}
void AutoVisitor::visit(WriteStmt& node) { node.expression->accept(*this); }
void AutoVisitor::visit(VarDeclStmt&) {}

Parser::Parser(std::string_view source) {
    mpk::source::SourceCursor cursor{std::string(source)};
    while (!cursor.atEnd()) {
        const auto ch = static_cast<unsigned char>(cursor.current());
        if (std::isspace(ch)) {
            cursor.advance();
            continue;
        }

        const auto start = cursor.position();
        const auto line = cursor.line();
        const auto column = cursor.column();
        if (std::isalpha(ch) || cursor.current() == '_') {
            while (std::isalnum(static_cast<unsigned char>(cursor.current())) || cursor.current() == '_') {
                cursor.advance();
            }
        } else if (std::isdigit(ch)) {
            while (std::isdigit(static_cast<unsigned char>(cursor.current()))) cursor.advance();
        } else if (std::string_view(";,()+-*/").find(cursor.current()) != std::string_view::npos) {
            cursor.advance();
        } else if (cursor.current() == ':' && cursor.peek() == '=') {
            cursor.advance();
            cursor.advance();
        } else {
            std::ostringstream message;
            message << "unexpected character '" << cursor.current() << "' at " << line << ':' << column;
            throw std::runtime_error(message.str());
        }
        tokens_.push_back({cursor.textFrom(start), line, column});
    }
    tokens_.push_back({"<eof>", cursor.line(), cursor.column()});
}
const Parser::Token& Parser::current() const { return tokens_.at(position_); }

bool Parser::match(std::string_view text) {
    if (current().text != text) return false;
    ++position_;
    return true;
}

const Parser::Token& Parser::expect(std::string_view text) {
    if (current().text != text) {
        std::ostringstream message;
        message << "expected '" << text << "' at " << current().line << ':' << current().column
                << ", got '" << current().text << "'";
        throw std::runtime_error(message.str());
    }
    return tokens_.at(position_++);
}

const Parser::Token& Parser::expectIdentifier() {
    const auto& token = current();
    constexpr std::string_view keywords[]{
        "begin", "end", "cycle", "if", "then", "else", "write", "var"
    };
    bool isKeyword = false;
    for (const auto keyword : keywords) {
        if (token.text == keyword) {
            isKeyword = true;
            break;
        }
    }
    if (isKeyword || token.text.empty() || (!std::isalpha(static_cast<unsigned char>(token.text.front())) && token.text.front() != '_')) {
        std::ostringstream message;
        message << "expected identifier at " << token.line << ':' << token.column;
        throw std::runtime_error(message.str());
    }
    ++position_;
    return token;
}

StmtPtr Parser::parse() {
    auto result = parseStatement();
    expect("<eof>");
    return result;
}

StmtPtr Parser::parseBlock() {
    expect("begin");
    auto block = std::make_unique<BlockStmt>();
    if (current().text == "end") {
        throw std::runtime_error("block must contain at least one statement");
    }
    while (current().text != "end" && current().text != "<eof>") {
        block->statements.push_back(parseStatement());
        if (current().text == "end") break;
        expect(";");
        if (current().text == "end") {
            throw std::runtime_error("a block cannot end with ';'");
        }
    }
    expect("end");
    return block;
}

StmtPtr Parser::parseStatement() {
    if (current().text == "begin") return parseBlock();
    if (match("cycle")) {
        auto count = parseExpression();
        return std::make_unique<CycleStmt>(std::move(count), parseStatement());
    }
    if (match("if")) {
        auto condition = parseExpression();
        expect("then");
        auto thenBranch = parseStatement();
        StmtPtr elseBranch;
        if (match("else")) elseBranch = parseStatement();
        return std::make_unique<IfStmt>(std::move(condition), std::move(thenBranch), std::move(elseBranch));
    }
    if (match("write")) {
        expect("(");
        auto expression = parseExpression();
        expect(")");
        return std::make_unique<WriteStmt>(std::move(expression));
    }
    if (match("var")) {
        std::vector<std::string> names;
        names.push_back(expectIdentifier().text);
        while (match(",")) names.push_back(expectIdentifier().text);
        return std::make_unique<VarDeclStmt>(std::move(names));
    }
    const auto identifier = expectIdentifier();
    expect(":=");
    return std::make_unique<AssignStmt>(identifier.text, parseExpression());
}

ExprPtr Parser::parseExpression() {
    auto result = parseTerm();
    while (current().text == "+" || current().text == "-") {
        const char operation = current().text.front();
        ++position_;
        result = std::make_unique<BinaryExpr>(operation, std::move(result), parseTerm());
    }
    return result;
}

ExprPtr Parser::parseTerm() {
    auto result = parseFactor();
    while (current().text == "*" || current().text == "/") {
        const char operation = current().text.front();
        ++position_;
        result = std::make_unique<BinaryExpr>(operation, std::move(result), parseFactor());
    }
    return result;
}

ExprPtr Parser::parseFactor() {
    if (match("(")) {
        auto result = parseExpression();
        expect(")");
        return result;
    }
    if (!current().text.empty() && std::isdigit(static_cast<unsigned char>(current().text.front()))) {
        const auto token = current();
        ++position_;
        try {
            return std::make_unique<IntegerExpr>(std::stoi(token.text));
        } catch (const std::out_of_range&) {
            throw std::runtime_error("integer literal out of range at " + std::to_string(token.line) + ':' + std::to_string(token.column));
        }
    }
    return std::make_unique<IdentifierExpr>(expectIdentifier().text);
}

}
