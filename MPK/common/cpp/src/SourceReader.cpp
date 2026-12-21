#include "SourceReader.hpp"

#include <fstream>
#include <iterator>

namespace mpk::source {

std::string readSource(std::istream& input) {
    return {std::istreambuf_iterator<char>(input), std::istreambuf_iterator<char>()};
}

std::string readSourceFile(const std::string& path) {
    std::ifstream input(path, std::ios::binary);
    if (!input) throw SourceReadError("Не удалось открыть файл: " + path);
    return readSource(input);
}

}
