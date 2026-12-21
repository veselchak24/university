#pragma once

#include <memory>
#include <string>
#include <string_view>
#include <vector>

namespace mpk {

class Visitor;

class Node {
public:
    virtual ~Node() = default;
    virtual void accept(Visitor& visitor) = 0;
};

class Expr : public Node {};
class Stmt : public Node {};

using ExprPtr = std::unique_ptr<Expr>;
using StmtPtr = std::unique_ptr<Stmt>;

class IdentifierExpr final : public Expr {
public:
    explicit IdentifierExpr(std::string value);
    std::string name;
    void accept(Visitor& visitor) override;
};

class IntegerExpr final : public Expr {
public:
    explicit IntegerExpr(int value);
    int value;
    void accept(Visitor& visitor) override;
};

class BinaryExpr final : public Expr {
public:
    BinaryExpr(char operation, ExprPtr left, ExprPtr right);
    char operation;
    ExprPtr left;
    ExprPtr right;
    void accept(Visitor& visitor) override;
};

class AssignStmt final : public Stmt {
public:
    AssignStmt(std::string target, ExprPtr expression);
    std::string target;
    ExprPtr expression;
    void accept(Visitor& visitor) override;
};

class CycleStmt final : public Stmt {
public:
    CycleStmt(ExprPtr count, StmtPtr body);
    ExprPtr count;
    StmtPtr body;
    void accept(Visitor& visitor) override;
};

class IfStmt final : public Stmt {
public:
    IfStmt(ExprPtr condition, StmtPtr thenBranch, StmtPtr elseBranch);
    ExprPtr condition;
    StmtPtr thenBranch;
    StmtPtr elseBranch;
    void accept(Visitor& visitor) override;
};

class BlockStmt final : public Stmt {
public:
    std::vector<StmtPtr> statements;
    void accept(Visitor& visitor) override;
};

class WriteStmt final : public Stmt {
public:
    explicit WriteStmt(ExprPtr expression);
    ExprPtr expression;
    void accept(Visitor& visitor) override;
};

class VarDeclStmt final : public Stmt {
public:
    explicit VarDeclStmt(std::vector<std::string> names);
    std::vector<std::string> names;
    void accept(Visitor& visitor) override;
};

class EmptyStmt final : public Stmt {
public:
    void accept(Visitor& visitor) override;
};

class Visitor {
public:
    virtual ~Visitor() = default;
    virtual void visit(IdentifierExpr& node);
    virtual void visit(IntegerExpr& node);
    virtual void visit(BinaryExpr& node);
    virtual void visit(AssignStmt& node);
    virtual void visit(CycleStmt& node);
    virtual void visit(IfStmt& node);
    virtual void visit(BlockStmt& node);
    virtual void visit(WriteStmt& node);
    virtual void visit(VarDeclStmt& node);
    virtual void visit(EmptyStmt& node);
};

class AutoVisitor : public Visitor {
public:
    void visit(BinaryExpr& node) override;
    void visit(AssignStmt& node) override;
    void visit(CycleStmt& node) override;
    void visit(IfStmt& node) override;
    void visit(BlockStmt& node) override;
    void visit(WriteStmt& node) override;
    void visit(VarDeclStmt& node) override;
};

class Parser {
public:
    explicit Parser(std::string_view source);
    StmtPtr parse();

private:
    struct Token {
        std::string text;
        std::size_t line = 1;
        std::size_t column = 1;
    };
    std::vector<Token> tokens_;
    std::size_t position_ = 0;

    const Token& current() const;
    bool match(std::string_view text);
    const Token& expect(std::string_view text);
    const Token& expectIdentifier();
    StmtPtr parseStatement();
    StmtPtr parseBlock();
    ExprPtr parseExpression();
    ExprPtr parseTerm();
    ExprPtr parseFactor();
};

std::string format(const Stmt& statement);

}
