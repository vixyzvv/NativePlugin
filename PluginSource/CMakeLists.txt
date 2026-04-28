cmake_minimum_required(VERSION 3.23)

project(NativePlugin)

add_library(${PROJECT_NAME} 
    SHARED
)

target_sources(${PROJECT_NAME}
    PRIVATE
        NativePlugin.cpp
)