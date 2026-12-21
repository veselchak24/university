#pragma once

#include <cstddef>
#include <string>

namespace mpk::source {

// Хранит текст и позицию следующего символа.
class SourceCursor {
public:
    explicit SourceCursor(std::string text);

    char current() const;
    char peek(std::size_t offset = 1) const;
    char advance();
    bool atEnd() const;
    std::size_t position() const;
    std::size_t line() const;
    std::size_t column() const;
    std::string textFrom(std::size_t start) const;

private:
    std::string text_;
    std::size_t position_ = 0;
    std::size_t line_ = 1;
    std::size_t column_ = 1;
};

}
