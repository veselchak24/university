cmake_minimum_required(VERSION 3.20)
project(MPKTask5 LANGUAGES CXX)

add_executable(mpk_task5
    src/main.cpp
    src/Lexer.cpp
    src/Parser.cpp
)

target_sources(mpk_task5 PRIVATE
    "../common/cpp/src/SourceCursor.cpp"
    "../common/cpp/src/SourceReader.cpp"
)
target_include_directories(mpk_task5 PRIVATE
    include
    "../common/cpp/include"
)
target_compile_features(mpk_task5 PRIVATE cxx_std_23)
