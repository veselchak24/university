#include "Lexer.hpp"
#include "Parser.hpp"
#include "SourceReader.hpp"

#include <iostream>
#include <string>

int main() {
    const std::string source = mpk::source::readSource(std::cin);

    try {
        Lexer lexer(source);
        Parser parser(lexer);
        parser.parseProgram();
        std::cout << "Program successfully recognized\n";
        return 0;
    } catch (const std::exception& error) {
        std::cerr << error.what() << '\n';
        return 1;
    }
}
