#pragma once

#include <istream>
#include <stdexcept>
#include <string>

namespace mpk::source {

std::string readSource(std::istream& input);

class SourceReadError : public std::runtime_error {
public:
    using std::runtime_error::runtime_error;
};

std::string readSourceFile(const std::string& path);

}
