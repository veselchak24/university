#pragma once

#include "Types.hpp"

#include <SDL_ttf.h>

#include <string_view>

namespace computer_graphics {

void setDrawColor(SDL_Renderer* renderer, Color color);
void putPixel(SDL_Renderer* renderer, int x, int y);
void drawLine(SDL_Renderer* renderer, int x0, int y0, int x1, int y1);
void drawText(SDL_Renderer* renderer, TTF_Font* font, std::string_view text,
              int x, int y, Color color, int maxWidth = 0);

} // namespace computer_graphics
