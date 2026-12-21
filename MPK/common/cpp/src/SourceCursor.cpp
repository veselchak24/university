#include "SourceCursor.hpp"

#include <utility>

namespace mpk::source {

SourceCursor::SourceCursor(std::string text) : text_(std::move(text)) {}

char SourceCursor::current() const {
    return peek(0);
}

char SourceCursor::peek(std::size_t offset) const {
    return offset < text_.size() - position_ ? text_[position_ + offset] : '\0';
}

char SourceCursor::advance() {
    if (atEnd()) return '\0';
    const char value = text_[position_++];
    if (value == '\n') {
        ++line_;
        column_ = 1;
    } else {
        ++column_;
    }
    return value;
}

bool SourceCursor::atEnd() const { return position_ == text_.size(); }
std::size_t SourceCursor::position() const { return position_; }
std::size_t SourceCursor::line() const { return line_; }
std::size_t SourceCursor::column() const { return column_; }

std::string SourceCursor::textFrom(std::size_t start) const {
    return text_.substr(start, position_ - start);
}

}
