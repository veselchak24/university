#include "Lexer.hpp"
#include "SourceReader.hpp"

#include <iostream>
#include <string>

int main() {
    const std::string input = mpk::source::readSource(std::cin);

    try {
        Lexer lexer(input);
        for (;;) {
            const Token token = lexer.next();
            std::cout << token.row << ':' << token.col << ' ' << tokenToString(token) << '\n';
            if (token.kind == Tok::EOF_TOKEN) break;
        }
    } catch (const LexerException& error) {
        std::cerr << error.what() << '\n';
        return 1;
    }

    return 0;
}
