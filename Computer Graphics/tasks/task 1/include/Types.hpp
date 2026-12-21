#pragma once

#include <SDL.h>

#include <functional>

namespace computer_graphics {

inline constexpr int kTopPanelHeight = 176;

struct Color {
    Uint8 red;
    Uint8 green;
    Uint8 blue;
    Uint8 alpha = 255;
};

struct PlotRect {
    int left;
    int top;
    int width;
    int height;
};

using PlotFunction = std::function<double(double)>;

namespace palette {
inline constexpr Color background{18, 22, 31};
inline constexpr Color panel{27, 33, 45};
inline constexpr Color panelBorder{56, 66, 82};
inline constexpr Color grid{44, 53, 68};
inline constexpr Color axis{142, 155, 174};
inline constexpr Color graph{92, 205, 255};
inline constexpr Color text{230, 236, 245};
inline constexpr Color mutedText{157, 170, 190};
inline constexpr Color accent{59, 131, 246};
} // namespace palette

} // namespace computer_graphics
