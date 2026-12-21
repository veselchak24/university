cmake_minimum_required(VERSION 3.20)

project(IS_Task_2_1 LANGUAGES CXX)

add_executable(task_2_1
    src/BidirectionalSearch.cpp
    src/ConsoleUI.cpp
    src/main.cpp
    src/Operations.cpp
    src/Search.cpp
    src/SearchCommon.cpp
)

target_include_directories(task_2_1 PRIVATE include)
target_compile_features(task_2_1 PRIVATE cxx_std_23)

if(MSVC)
    target_compile_options(task_2_1 PRIVATE /utf-8)
endif()
