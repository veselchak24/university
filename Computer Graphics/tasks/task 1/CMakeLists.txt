cmake_minimum_required(VERSION 3.21)

project(ComputerGraphicsTask1 LANGUAGES CXX)

add_executable(task_1
    src/main.cpp
    src/Expression.cpp
    src/Plotter.cpp
    src/Rasterizer.cpp
)

target_include_directories(task_1 PRIVATE include)
target_compile_features(task_1 PRIVATE cxx_std_23)

find_package(SDL2 CONFIG REQUIRED)
find_package(SDL2_ttf CONFIG REQUIRED)

if(TARGET SDL2::SDL2main)
    target_link_libraries(task_1 PRIVATE SDL2::SDL2main)
endif()

target_link_libraries(task_1 PRIVATE SDL2::SDL2 SDL2_ttf::SDL2_ttf)

add_custom_command(TARGET task_1 POST_BUILD
    COMMAND ${CMAKE_COMMAND} -E copy
        $<TARGET_RUNTIME_DLLS:task_1>
        $<TARGET_FILE_DIR:task_1>
    COMMAND_EXPAND_LISTS
    COMMENT "Copying SDL runtime DLLs beside task_1"
)
