cmake_minimum_required(VERSION 3.20)
project(PuzzleOracle LANGUAGES CXX)

# Эталон использует исходники A* предыдущей лабораторной.
set(PREVIOUS "${CMAKE_CURRENT_SOURCE_DIR}/../../../task 2.2")
add_executable(puzzle_oracle
    main.cpp
    "${PREVIOUS}/src/Puzzle.cpp"
    "${PREVIOUS}/src/algorithms/AStar.cpp"
    "${PREVIOUS}/src/algorithms/Heuristic.cpp"
    "${PREVIOUS}/src/algorithms/SearchCommon.cpp"
)
target_include_directories(puzzle_oracle PRIVATE "${PREVIOUS}/include" "${PREVIOUS}/src/algorithms")
target_compile_features(puzzle_oracle PRIVATE cxx_std_23)
if(MSVC)
    target_compile_options(puzzle_oracle PRIVATE /utf-8 /W4)
else()
    target_compile_options(puzzle_oracle PRIVATE -Wall -Wextra -Wpedantic)
endif()
