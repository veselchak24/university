#include "Lexer.hpp"
#include "Parser.hpp"
#include "SourceReader.hpp"

#include <iostream>
#include <string>
#include <utility>

int main(int argc, char* argv[]) {
    if (argc > 2) {
        std::cerr << "Использование: mpk_task5 [файл]\n";
        return 2;
    }

    try {
        std::string source;
        if (argc == 2) {
            source = mpk::source::readSourceFile(argv[1]);
        } else {
            source = mpk::source::readSource(std::cin);
        }

        Parser parser(Lexer(std::move(source)));
        parser.parseProgram();
        std::cout << "Программа распознана\n";
        return 0;
    } catch (const mpk::source::SourceReadError& error) {
        std::cerr << error.what() << '\n';
        return 2;
    } catch (const LexicalError& error) {
        std::cerr << "Лексическая ошибка: " << error.what() << '\n';
        return 1;
    } catch (const SyntaxError& error) {
        std::cerr << "Синтаксическая ошибка: " << error.what() << '\n';
        return 1;
    }
}
