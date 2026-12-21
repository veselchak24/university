cmake_minimum_required(VERSION 3.20)
project(mpk_task6 LANGUAGES CXX)

add_executable(mpk_task6
    src/main.cpp
    src/Lexer.cpp
    src/Parser.cpp
    src/Printer.cpp
)
target_sources(mpk_task6 PRIVATE
    "../common/cpp/src/SourceCursor.cpp"
    "../common/cpp/src/SourceReader.cpp"
)
target_include_directories(mpk_task6 PRIVATE
    include
    "../common/cpp/include"
)
target_compile_features(mpk_task6 PRIVATE cxx_std_23)
