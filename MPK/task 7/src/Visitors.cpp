#include "Visitors.hpp"

#include <algorithm>
#include <sstream>

namespace mpk {
namespace {

std::size_t statementCount(const Stmt& statement) {
    if (const auto* block = dynamic_cast<const BlockStmt*>(&statement)) return block->statements.size();
    return 1;
}

int expressionCost(const Expr& expression) {
    const auto* binary = dynamic_cast<const BinaryExpr*>(&expression);
    if (!binary) return 0;
    const int operationCost = binary->operation == '*' || binary->operation == '/' ? 3 : 1;
    return expressionCost(*binary->left) + expressionCost(*binary->right) + operationCost;
}

std::string expressionText(const Expr& expression) {
    if (const auto* identifier = dynamic_cast<const IdentifierExpr*>(&expression)) return identifier->name;
    if (const auto* integer = dynamic_cast<const IntegerExpr*>(&expression)) return std::to_string(integer->value);
    const auto& binary = dynamic_cast<const BinaryExpr&>(expression);
    return '(' + expressionText(*binary.left) + ' ' + binary.operation + ' ' + expressionText(*binary.right) + ')';
}

class PrettyPrinter final : public Visitor {
public:
    std::string result;

    void visit(IdentifierExpr& node) override { result += node.name; }
    void visit(IntegerExpr& node) override { result += std::to_string(node.value); }
    void visit(BinaryExpr& node) override {
        result += '(';
        node.left->accept(*this);
        result += ' ';
        result += node.operation;
        result += ' ';
        node.right->accept(*this);
        result += ')';
    }
    void visit(AssignStmt& node) override {
        indent();
        result += node.target + " := ";
        node.expression->accept(*this);
    }
    void visit(CycleStmt& node) override {
        indent();
        result += "cycle ";
        node.count->accept(*this);
        result += '\n';
        ++depth_;
        node.body->accept(*this);
        --depth_;
    }
    void visit(IfStmt& node) override {
        indent();
        result += "if ";
        node.condition->accept(*this);
        result += " then\n";
        ++depth_;
        node.thenBranch->accept(*this);
        --depth_;
        if (node.elseBranch) {
            result += '\n';
            indent();
            result += "else\n";
            ++depth_;
            node.elseBranch->accept(*this);
            --depth_;
        }
    }
    void visit(BlockStmt& node) override {
        indent();
        result += "begin";
        ++depth_;
        for (std::size_t i = 0; i < node.statements.size(); ++i) {
            result += '\n';
            node.statements[i]->accept(*this);
            if (i + 1 < node.statements.size()) result += ';';
        }
        --depth_;
        result += '\n';
        indent();
        result += "end";
    }
    void visit(WriteStmt& node) override {
        indent();
        result += "write(";
        node.expression->accept(*this);
        result += ')';
    }
    void visit(VarDeclStmt& node) override {
        indent();
        result += "var ";
        for (std::size_t i = 0; i < node.names.size(); ++i) {
            if (i) result += ',';
            result += node.names[i];
        }
    }
    void visit(EmptyStmt&) override { indent(); }

private:
    std::size_t depth_ = 0;
    void indent() { result.append(depth_ * 2, ' '); }
};

}

void LoopBodyAverageVisitor::visit(CycleStmt& node) {
    bodySizes_.push_back(statementCount(*node.body));
    AutoVisitor::visit(node);
}

double LoopBodyAverageVisitor::average() const {
    if (bodySizes_.empty()) return 0.0;
    std::size_t total = 0;
    for (const auto size : bodySizes_) total += size;
    return static_cast<double>(total) / static_cast<double>(bodySizes_.size());
}

const std::vector<std::size_t>& LoopBodyAverageVisitor::bodySizes() const { return bodySizes_; }

void VariableFrequencyVisitor::visit(IdentifierExpr& node) { ++frequency_[node.name]; }
void VariableFrequencyVisitor::visit(AssignStmt& node) {
    ++frequency_[node.target];
    node.expression->accept(*this);
}

std::optional<std::pair<std::string, std::size_t>> VariableFrequencyVisitor::mostFrequent() const {
    if (frequency_.empty()) return std::nullopt;
    const auto winner = std::max_element(frequency_.begin(), frequency_.end(), [](const auto& left, const auto& right) {
        if (left.second != right.second) return left.second < right.second;
        return left.first > right.first;
    });
    return *winner;
}

void ExpressionCostVisitor::visit(IdentifierExpr& node) { costs_.emplace_back(node.name, 0); }
void ExpressionCostVisitor::visit(IntegerExpr& node) { costs_.emplace_back(std::to_string(node.value), 0); }
void ExpressionCostVisitor::visit(BinaryExpr& node) {
    node.left->accept(*this);
    node.right->accept(*this);
    costs_.emplace_back(expressionText(node), expressionCost(node));
}
void ExpressionCostVisitor::visit(AssignStmt& node) { node.expression->accept(*this); }
void ExpressionCostVisitor::visit(CycleStmt& node) {
    node.count->accept(*this);
    node.body->accept(*this);
}
void ExpressionCostVisitor::visit(IfStmt& node) {
    node.condition->accept(*this);
    node.thenBranch->accept(*this);
    if (node.elseBranch) node.elseBranch->accept(*this);
}
void ExpressionCostVisitor::visit(WriteStmt& node) { node.expression->accept(*this); }
const std::vector<std::pair<std::string, int>>& ExpressionCostVisitor::costs() const { return costs_; }

RenameVariableVisitor::RenameVariableVisitor(std::string from, std::string to)
    : from_(std::move(from)), to_(std::move(to)) {}
void RenameVariableVisitor::visit(IdentifierExpr& node) {
    if (node.name == from_) node.name = to_;
}
void RenameVariableVisitor::visit(AssignStmt& node) {
    if (node.target == from_) node.target = to_;
    node.expression->accept(*this);
}
void RenameVariableVisitor::visit(VarDeclStmt& node) {
    for (auto& name : node.names) if (name == from_) name = to_;
}

void MaxNestingVisitor::visit(CycleStmt& node) {
    node.count->accept(*this);
    ++cycleDepth_;
    ++constructDepth_;
    maxCycleDepth_ = std::max(maxCycleDepth_, cycleDepth_);
    maxConstructDepth_ = std::max(maxConstructDepth_, constructDepth_);
    node.body->accept(*this);
    --constructDepth_;
    --cycleDepth_;
}
void MaxNestingVisitor::visit(IfStmt& node) {
    node.condition->accept(*this);
    ++constructDepth_;
    maxConstructDepth_ = std::max(maxConstructDepth_, constructDepth_);
    node.thenBranch->accept(*this);
    if (node.elseBranch) node.elseBranch->accept(*this);
    --constructDepth_;
}
std::size_t MaxNestingVisitor::maxCycleDepth() const { return maxCycleDepth_; }
std::size_t MaxNestingVisitor::maxConstructDepth() const { return maxConstructDepth_; }

std::string format(const Stmt& statement) {
    PrettyPrinter printer;
    const_cast<Stmt&>(statement).accept(printer);
    return printer.result;
}

}
