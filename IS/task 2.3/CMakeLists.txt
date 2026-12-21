cmake_minimum_required(VERSION 3.20)

project(IS_Task_2_3 LANGUAGES CXX)

add_executable(task_2_3
    src/algorithms/BFS.cpp
    src/algorithms/DFS.cpp
    src/algorithms/IDS.cpp
    src/algorithms/SearchCommon.cpp
    src/Console.cpp
    src/RiverCrossing.cpp
    src/Search.cpp
    src/main.cpp
)

target_include_directories(task_2_3 PRIVATE include src/algorithms)
target_compile_features(task_2_3 PRIVATE cxx_std_23)

if(MSVC)
    target_compile_options(task_2_3 PRIVATE /utf-8 /W4)
else()
    target_compile_options(task_2_3 PRIVATE -Wall -Wextra -Wpedantic)
endif()
