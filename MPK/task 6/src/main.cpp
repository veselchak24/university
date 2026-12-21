#include "Lexer.hpp"
#include "Parser.hpp"
#include "Printer.hpp"
#include "SourceReader.hpp"

#include <iostream>
#include <string>

int main() {
    const std::string source = mpk::source::readSource(std::cin);
    try {
        Lexer lexer(source);
        Parser parser(lexer.tokenize());
        const auto program = parser.parseProgram();
        std::cout << printAst(*program) << '\n';
        return 0;
    } catch (const std::exception& error) {
        std::cerr << "Ошибка: " << error.what() << '\n';
        return 1;
    }
}
