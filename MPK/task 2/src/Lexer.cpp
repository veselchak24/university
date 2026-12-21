#include "Lexer.hpp"

#include <limits>
#include <sstream>
#include <utility>

namespace {

bool isLetter(char ch) {
    return (ch >= 'a' && ch <= 'z') || (ch >= 'A' && ch <= 'Z');
}

bool isDigit(char ch) {
    return ch >= '0' && ch <= '9';
}

bool isIdentifierPart(char ch) {
    return isLetter(ch) || isDigit(ch);
}

bool isSpace(char ch) {
    return ch == ' ' || ch == '\t' || ch == '\n' || ch == '\r' || ch == '\f' || ch == '\v';
}

}

Lexer::Lexer(std::string input) : cursor_(std::move(input)) {}

void Lexer::skipTrivia() {
    for (;;) {
        while (isSpace(cursor_.current())) {
            cursor_.advance();
        }

        if (cursor_.current() == '/' && cursor_.peek() == '/') {
            while (cursor_.current() != '\0' && cursor_.current() != '\n') {
                cursor_.advance();
            }
            continue;
        }

        if (cursor_.current() == '{') {
            const auto commentRow = static_cast<int>(cursor_.line());
            const auto commentCol = static_cast<int>(cursor_.column());
            cursor_.advance();
            while (cursor_.current() != '\0' && cursor_.current() != '}') {
                cursor_.advance();
            }
            if (cursor_.current() == '\0') {
                fail(commentRow, commentCol, "Незакрытый комментарий: ожидалась '}'");
            }
            cursor_.advance();
            continue;
        }

        return;
    }
}

Token Lexer::makeToken(Tok kind, int row, int col, std::size_t start) {
    Token token;
    token.kind = kind;
    token.text = cursor_.textFrom(start);
    token.row = row;
    token.col = col;
    return token;
}

Token Lexer::next() {
    skipTrivia();

    const auto tokenRow = static_cast<int>(cursor_.line());
    const auto tokenCol = static_cast<int>(cursor_.column());
    const std::size_t start = cursor_.position();
    const char ch = cursor_.current();

    if (ch == '\0') {
        return Token{Tok::EOF_TOKEN, "", 0, tokenRow, tokenCol};
    }

    if (isLetter(ch)) {
        cursor_.advance();
        while (isIdentifierPart(cursor_.current())) {
            cursor_.advance();
        }
        auto token = makeToken(Tok::ID, tokenRow, tokenCol, start);
        if (token.text == "begin") token.kind = Tok::BEGIN;
        else if (token.text == "end") token.kind = Tok::END;
        else if (token.text == "cycle") token.kind = Tok::CYCLE;
        else if (token.text == "div") token.kind = Tok::DIV;
        else if (token.text == "mod") token.kind = Tok::MOD;
        else if (token.text == "and") token.kind = Tok::AND;
        else if (token.text == "or") token.kind = Tok::OR;
        else if (token.text == "not") token.kind = Tok::NOT;
        return token;
    }

    if (isDigit(ch)) {
        int value = 0;
        while (isDigit(cursor_.current())) {
            const int digit = cursor_.current() - '0';
            if (value > (std::numeric_limits<int>::max() - digit) / 10) {
                fail(tokenRow, tokenCol, "Целое число не помещается в int");
            }
            value = value * 10 + digit;
            cursor_.advance();
        }
        auto token = makeToken(Tok::INUM, tokenRow, tokenCol, start);
        token.value = value;
        return token;
    }

    cursor_.advance();
    Tok kind;
    switch (ch) {
    case ';': kind = Tok::SEMICOLON; break;
    case ',': kind = Tok::COMMA; break;
    case ':':
        if (cursor_.current() == '=') { cursor_.advance(); kind = Tok::ASSIGN; }
        else kind = Tok::COLON;
        break;
    case '+':
        if (cursor_.current() == '=') { cursor_.advance(); kind = Tok::PLUS_ASSIGN; }
        else kind = Tok::PLUS;
        break;
    case '-':
        if (cursor_.current() == '=') { cursor_.advance(); kind = Tok::MINUS_ASSIGN; }
        else kind = Tok::MINUS;
        break;
    case '*':
        if (cursor_.current() == '=') { cursor_.advance(); kind = Tok::MULTIPLY_ASSIGN; }
        else kind = Tok::MULTIPLY;
        break;
    case '/':
        if (cursor_.current() == '=') { cursor_.advance(); kind = Tok::DIVIDE_ASSIGN; }
        else kind = Tok::DIVIDE;
        break;
    case '>':
        if (cursor_.current() == '=') { cursor_.advance(); kind = Tok::GREATER_EQUAL; }
        else kind = Tok::GREATER;
        break;
    case '<':
        if (cursor_.current() == '=') { cursor_.advance(); kind = Tok::LESS_EQUAL; }
        else if (cursor_.current() == '>') { cursor_.advance(); kind = Tok::NOT_EQUAL; }
        else kind = Tok::LESS;
        break;
    case '=': kind = Tok::EQUAL; break;
    default:
        fail(tokenRow, tokenCol, "Недопустимый символ");
    }

    return makeToken(kind, tokenRow, tokenCol, start);
}

[[noreturn]] void Lexer::fail(int row, int col, std::string_view message) const {
    std::ostringstream description;
    description << "Лексическая ошибка (" << row << ':' << col << "): " << message;
    throw LexerException(description.str());
}

std::string_view tokName(Tok kind) {
    switch (kind) {
    case Tok::EOF_TOKEN: return "EOF";
    case Tok::ID: return "ID";
    case Tok::INUM: return "INUM";
    case Tok::COLON: return "COLON";
    case Tok::SEMICOLON: return "SEMICOLON";
    case Tok::COMMA: return "COMMA";
    case Tok::ASSIGN: return "ASSIGN";
    case Tok::PLUS: return "PLUS";
    case Tok::MINUS: return "MINUS";
    case Tok::MULTIPLY: return "MULTIPLY";
    case Tok::DIVIDE: return "DIVIDE";
    case Tok::DIV: return "DIV";
    case Tok::MOD: return "MOD";
    case Tok::AND: return "AND";
    case Tok::OR: return "OR";
    case Tok::NOT: return "NOT";
    case Tok::PLUS_ASSIGN: return "PLUS_ASSIGN";
    case Tok::MINUS_ASSIGN: return "MINUS_ASSIGN";
    case Tok::MULTIPLY_ASSIGN: return "MULTIPLY_ASSIGN";
    case Tok::DIVIDE_ASSIGN: return "DIVIDE_ASSIGN";
    case Tok::GREATER: return "GREATER";
    case Tok::LESS: return "LESS";
    case Tok::GREATER_EQUAL: return "GREATER_EQUAL";
    case Tok::LESS_EQUAL: return "LESS_EQUAL";
    case Tok::EQUAL: return "EQUAL";
    case Tok::NOT_EQUAL: return "NOT_EQUAL";
    case Tok::BEGIN: return "BEGIN";
    case Tok::END: return "END";
    case Tok::CYCLE: return "CYCLE";
    }
    return "UNKNOWN";
}

std::string tokenToString(const Token& token) {
    std::ostringstream result;
    result << tokName(token.kind);
    if (token.kind == Tok::ID) result << ' ' << token.text;
    if (token.kind == Tok::INUM) result << ' ' << token.value;
    return result.str();
}
