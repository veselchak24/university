cmake_minimum_required(VERSION 3.20)

project(IS_Task_2_4 LANGUAGES CXX)

add_executable(task_2_4
    src/Gomoku.cpp
    src/GomokuAI.cpp
    src/GomokuConsole.cpp
    src/Minimax.cpp
    src/main.cpp
)

target_include_directories(task_2_4 PRIVATE include)
target_compile_features(task_2_4 PRIVATE cxx_std_23)

if(MSVC)
    target_compile_options(task_2_4 PRIVATE /utf-8 /W4)
else()
    target_compile_options(task_2_4 PRIVATE -Wall -Wextra -Wpedantic)
endif()
