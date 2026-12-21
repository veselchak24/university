#include "Language.hpp"
#include "Visitors.hpp"
#include "SourceReader.hpp"

#include <iomanip>
#include <iostream>
#include <stdexcept>

int main(int argc, char** argv) {
    try {
        std::string sourcePath;
        std::string renameFrom;
        std::string renameTo;
        for (int i = 1; i < argc; ++i) {
            const std::string argument = argv[i];
            if (argument == "--rename") {
                if (i + 2 >= argc) throw std::runtime_error("--rename requires old and new names");
                renameFrom = argv[++i];
                renameTo = argv[++i];
            } else if (sourcePath.empty()) {
                sourcePath = argument;
            } else {
                throw std::runtime_error("unexpected command-line argument: " + argument);
            }
        }
        const auto source = sourcePath.empty()
            ? mpk::source::readSource(std::cin)
            : mpk::source::readSourceFile(sourcePath);
        mpk::Parser parser(source);
        auto program = parser.parse();

        if (!renameFrom.empty()) {
            mpk::RenameVariableVisitor rename(renameFrom, renameTo);
            program->accept(rename);
        }

        mpk::LoopBodyAverageVisitor loopAverage;
        mpk::VariableFrequencyVisitor variableFrequency;
        mpk::ExpressionCostVisitor expressionCosts;
        mpk::MaxNestingVisitor nesting;
        program->accept(loopAverage);
        program->accept(variableFrequency);
        program->accept(expressionCosts);
        program->accept(nesting);

        std::cout << "Pretty print:\n" << mpk::format(*program) << "\n\n";
        std::cout << "Loop body statement counts:";
        for (const auto size : loopAverage.bodySizes()) std::cout << ' ' << size;
        std::cout << "\nAverage: " << std::fixed << std::setprecision(2) << loopAverage.average() << '\n';
        if (const auto variable = variableFrequency.mostFrequent()) {
            std::cout << "Most used variable: " << variable->first << " (" << variable->second << ")\n";
        } else {
            std::cout << "Most used variable: none\n";
        }
        std::cout << "Expression costs:";
        for (const auto& [expression, cost] : expressionCosts.costs()) {
            std::cout << "\n  " << expression << " = " << cost;
        }
        std::cout << "\nMaximum cycle nesting: " << nesting.maxCycleDepth()
                  << "\nMaximum cycle/if nesting: " << nesting.maxConstructDepth() << '\n';
    } catch (const std::exception& error) {
        std::cerr << "error: " << error.what() << '\n';
        return 1;
    }
}
