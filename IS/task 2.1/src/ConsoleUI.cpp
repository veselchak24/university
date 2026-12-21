#include "ConsoleUI.hpp"

#include <algorithm>
#include <iomanip>
#include <iostream>
#include <sstream>

#ifdef _WIN32
#define NOMINMAX
#include <Windows.h>
#endif

namespace state_search::console {

void initialize() {
#ifdef _WIN32
    SetConsoleCP(CP_UTF8);
    SetConsoleOutputCP(CP_UTF8);
#endif
}

void printWelcome() {
    std::cout << "Поиск в пространстве состояний\n";
}

bool readNumber(std::string_view prompt, int& value) {
    std::string line;
    while (true) {
        std::cout << prompt;
        if (!std::getline(std::cin, line)) return false;
        std::istringstream input(line);
        char extra;
        if ((input >> value) && !(input >> extra)) return true;
        std::cout << "Введите одно целое число.\n";
    }
}

bool readOperations(std::vector<Operation>& operations) {
    std::cout << "Доступные операции: +3, *2, -2\nВведите операции через пробел\n> ";
    std::string line;
    if (!std::getline(std::cin, line)) return false;
    std::istringstream input(line);
    std::string token;
    while (input >> token) {
        const auto operation = parseOperationToken(token);
        if (!operation) {
            std::cout << "Неизвестная операция: " << token << '\n';
        } else if (std::find(operations.begin(), operations.end(), *operation) == operations.end()) {
            operations.push_back(*operation);
        }
    }
    return true;
}

namespace {

std::size_t textWidth(const std::string& text) {
    return static_cast<std::size_t>(std::count_if(text.begin(), text.end(),
        [](unsigned char ch) { return (ch & 0xC0) != 0x80; }));
}

std::string alignText(const std::string& text, std::size_t width, bool right) {
    const std::string padding(width > textWidth(text) ? width - textWidth(text) : 0, ' ');
    return right ? padding + text : text + padding;
}

}

void printResults(int start, int target, const std::vector<SearchResult>& results) {
    const std::vector<std::string> headers{"Метод", "Длина решения", "Узлов рассмотрено", "Время, мс"};
    std::vector<std::size_t> widths;
    for (const auto& header : headers) widths.push_back(textWidth(header));

    std::vector<std::vector<std::string>> rows;
    for (const auto& result : results) {
        std::ostringstream time;
        time << std::fixed << std::setprecision(3) << result.elapsed.count() / 1'000'000.0;
        rows.push_back({result.method, result.length >= 0 ? std::to_string(result.length) : "-",
                        std::to_string(result.visited_nodes), time.str()});
        for (std::size_t i = 0; i < widths.size(); ++i) {
            widths[i] = std::max(widths[i], textWidth(rows.back()[i]));
        }
    }

    std::cout << "\nНачальное число -> конечное: " << start << " -> " << target << "\n\n";
    const auto printRow = [&](const std::vector<std::string>& row) {
        for (std::size_t i = 0; i < widths.size(); ++i) {
            if (i != 0) std::cout << " | ";
            std::cout << alignText(row[i], widths[i], i != 0);
        }
        std::cout << '\n';
    };
    printRow(headers);
    for (const auto& row : rows) printRow(row);
    for (const auto& result : results) {
        if (result.length < 0) std::cout << result.method << ": " << result.message << '\n';
    }
}
void printSearchError(std::string_view message) {
    std::cout << "Ошибка поиска: " << message << '\n';
}

}





