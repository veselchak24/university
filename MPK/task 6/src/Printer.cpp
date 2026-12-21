#include "Printer.hpp"

#include <string>

namespace {
void indent(std::string& output, int depth) {
    output.append(static_cast<std::size_t>(depth) * 2, ' ');
}

void printExpression(const ExprNode& expression, std::string& output) {
    if (const auto* id = dynamic_cast<const IdNode*>(&expression)) {
        output += "Id(" + id->name + ")";
    } else if (const auto* number = dynamic_cast<const IntNumNode*>(&expression)) {
        output += "Int(" + std::to_string(number->number) + ")";
    } else if (const auto* binary = dynamic_cast<const BinaryNode*>(&expression)) {
        output += "Binary('";
        output += binary->op == 'd' ? "div" : binary->op == 'm' ? "mod" : std::string(1, binary->op);
        output += "')\n";
        printExpression(*binary->left, output);
        output += '\n';
        printExpression(*binary->right, output);
    } else if (const auto* unary = dynamic_cast<const UnaryNode*>(&expression)) {
        output += "Unary('" + std::string(1, unary->op) + "')\n";
        printExpression(*unary->operand, output);
    }
}

void printStatement(const StatementNode& statement, std::string& output, int depth) {
    indent(output, depth);
    if (const auto* block = dynamic_cast<const BlockNode*>(&statement)) {
        output += "Block\n";
        for (const auto& child : block->statements) printStatement(*child, output, depth + 1);
    } else if (const auto* assign = dynamic_cast<const AssignNode*>(&statement)) {
        output += "Assign(" + assign->id + ")\n";
        indent(output, depth + 1);
        printExpression(*assign->expr, output);
        output += '\n';
    } else if (const auto* loop = dynamic_cast<const WhileNode*>(&statement)) {
        output += "While\n";
        indent(output, depth + 1);
        printExpression(*loop->expr, output);
        output += '\n';
        printStatement(*loop->body, output, depth + 1);
    } else if (const auto* loop = dynamic_cast<const CycleNode*>(&statement)) {
        output += "Cycle\n";
        indent(output, depth + 1);
        printExpression(*loop->expr, output);
        output += '\n';
        printStatement(*loop->body, output, depth + 1);
    } else if (const auto* repeat = dynamic_cast<const RepeatNode*>(&statement)) {
        output += "Repeat\n";
        for (const auto& child : repeat->statements) printStatement(*child, output, depth + 1);
        indent(output, depth + 1);
        output += "Until\n";
        indent(output, depth + 2);
        printExpression(*repeat->expr, output);
        output += '\n';
    } else if (const auto* loop = dynamic_cast<const ForNode*>(&statement)) {
        output += "For(" + loop->id + ")\n";
        indent(output, depth + 1);
        output += "From: ";
        printExpression(*loop->from, output);
        output += '\n';
        indent(output, depth + 1);
        output += "To: ";
        printExpression(*loop->to, output);
        output += '\n';
        printStatement(*loop->body, output, depth + 1);
    } else if (const auto* write = dynamic_cast<const WriteNode*>(&statement)) {
        output += "Write\n";
        indent(output, depth + 1);
        printExpression(*write->expr, output);
        output += '\n';
    } else if (const auto* branch = dynamic_cast<const IfNode*>(&statement)) {
        output += "If\n";
        indent(output, depth + 1);
        output += "Condition: ";
        printExpression(*branch->expr, output);
        output += '\n';
        indent(output, depth + 1);
        output += "Then\n";
        printStatement(*branch->thenBranch, output, depth + 2);
        if (branch->elseBranch) {
            indent(output, depth + 1);
            output += "Else\n";
            printStatement(*branch->elseBranch, output, depth + 2);
        }
    } else if (const auto* variables = dynamic_cast<const VarDefNode*>(&statement)) {
        output += "VarDef(";
        for (std::size_t i = 0; i < variables->variables.size(); ++i) {
            if (i != 0) output += ", ";
            output += variables->variables[i];
        }
        output += ")\n";
    }
}
}

std::string printAst(const StatementNode& root) {
    std::string output;
    printStatement(root, output, 0);
    if (!output.empty() && output.back() == '\n') output.pop_back();
    return output;
}
