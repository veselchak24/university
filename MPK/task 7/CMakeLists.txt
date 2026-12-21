cmake_minimum_required(VERSION 3.20)
project(mpk_task_7 LANGUAGES CXX)

add_executable(mpk_task_7
    src/main.cpp
    src/Language.cpp
    src/Visitors.cpp
)
target_sources(mpk_task_7 PRIVATE
    "../common/cpp/src/SourceCursor.cpp"
    "../common/cpp/src/SourceReader.cpp"
)
target_include_directories(mpk_task_7 PRIVATE
    include
    "../common/cpp/include"
)
target_compile_features(mpk_task_7 PRIVATE cxx_std_23)
