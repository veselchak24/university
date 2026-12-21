#pragma once

#include <memory>
#include <string>
#include <vector>

struct ExprNode {
    virtual ~ExprNode() = default;
};

using Expr = std::unique_ptr<ExprNode>;

struct IdNode final : ExprNode {
    explicit IdNode(std::string value) : name(std::move(value)) {}
    std::string name;
};

struct IntNumNode final : ExprNode {
    explicit IntNumNode(int value) : number(value) {}
    int number;
};

struct BinaryNode final : ExprNode {
    BinaryNode(Expr lhs, Expr rhs, char operation)
        : left(std::move(lhs)), right(std::move(rhs)), op(operation) {}
    Expr left;
    Expr right;
    char op;
};

struct UnaryNode final : ExprNode {
    UnaryNode(char operation, Expr value) : op(operation), operand(std::move(value)) {}
    char op;
    Expr operand;
};

struct StatementNode {
    virtual ~StatementNode() = default;
};

using Statement = std::unique_ptr<StatementNode>;

struct AssignNode final : StatementNode {
    AssignNode(std::string target, Expr value) : id(std::move(target)), expr(std::move(value)) {}
    std::string id;
    Expr expr;
};

struct BlockNode final : StatementNode {
    std::vector<Statement> statements;
};

struct WhileNode final : StatementNode {
    WhileNode(Expr condition, Statement statement)
        : expr(std::move(condition)), body(std::move(statement)) {}
    Expr expr;
    Statement body;
};

struct CycleNode final : StatementNode {
    CycleNode(Expr count, Statement statement)
        : expr(std::move(count)), body(std::move(statement)) {}
    Expr expr;
    Statement body;
};

struct RepeatNode final : StatementNode {
    RepeatNode(std::vector<Statement> body, Expr condition)
        : statements(std::move(body)), expr(std::move(condition)) {}
    std::vector<Statement> statements;
    Expr expr;
};

struct ForNode final : StatementNode {
    ForNode(std::string variable, Expr first, Expr last, Statement statement)
        : id(std::move(variable)), from(std::move(first)), to(std::move(last)), body(std::move(statement)) {}
    std::string id;
    Expr from;
    Expr to;
    Statement body;
};

struct WriteNode final : StatementNode {
    explicit WriteNode(Expr value) : expr(std::move(value)) {}
    Expr expr;
};

struct IfNode final : StatementNode {
    IfNode(Expr condition, Statement thenStatement, Statement elseStatement = {})
        : expr(std::move(condition)), thenBranch(std::move(thenStatement)), elseBranch(std::move(elseStatement)) {}
    Expr expr;
    Statement thenBranch;
    Statement elseBranch;
};

struct VarDefNode final : StatementNode {
    explicit VarDefNode(std::vector<std::string> names) : variables(std::move(names)) {}
    std::vector<std::string> variables;
};
