#pragma once

#include "Language.hpp"

#include <map>
#include <optional>
#include <string>
#include <utility>
#include <vector>

namespace mpk {

class LoopBodyAverageVisitor final : public AutoVisitor {
public:
    void visit(CycleStmt& node) override;
    double average() const;
    const std::vector<std::size_t>& bodySizes() const;

private:
    std::vector<std::size_t> bodySizes_;
};

class VariableFrequencyVisitor final : public AutoVisitor {
public:
    void visit(IdentifierExpr& node) override;
    void visit(AssignStmt& node) override;
    std::optional<std::pair<std::string, std::size_t>> mostFrequent() const;

private:
    std::map<std::string, std::size_t> frequency_;
};

class ExpressionCostVisitor final : public AutoVisitor {
public:
    void visit(IdentifierExpr& node) override;
    void visit(IntegerExpr& node) override;
    void visit(BinaryExpr& node) override;
    void visit(AssignStmt& node) override;
    void visit(CycleStmt& node) override;
    void visit(IfStmt& node) override;
    void visit(WriteStmt& node) override;
    const std::vector<std::pair<std::string, int>>& costs() const;

private:
    int costOf(const Expr& expression);
    std::vector<std::pair<std::string, int>> costs_;
};

class RenameVariableVisitor final : public AutoVisitor {
public:
    RenameVariableVisitor(std::string from, std::string to);
    void visit(IdentifierExpr& node) override;
    void visit(AssignStmt& node) override;
    void visit(VarDeclStmt& node) override;

private:
    std::string from_;
    std::string to_;
};

class MaxNestingVisitor final : public AutoVisitor {
public:
    void visit(CycleStmt& node) override;
    void visit(IfStmt& node) override;
    std::size_t maxCycleDepth() const;
    std::size_t maxConstructDepth() const;

private:
    std::size_t constructDepth_ = 0;
    std::size_t cycleDepth_ = 0;
    std::size_t maxConstructDepth_ = 0;
    std::size_t maxCycleDepth_ = 0;
};

}
