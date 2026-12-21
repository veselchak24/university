#pragma once

#include "Types.hpp"

#include <SDL_ttf.h>

#include <utility>

namespace computer_graphics {

PlotRect makePlotRect(int width, int height);
std::pair<double, double> findYBounds(PlotFunction function, double xMin, double xMax, int sampleCount);
int mapX(double x, double xMin, double xMax, const PlotRect& plot);
int mapY(double y, double yMin, double yMax, const PlotRect& plot);

void drawFunction(SDL_Renderer* renderer, PlotFunction function, double xMin, double xMax,
                  const PlotRect& plot, double yMin, double yMax);
void drawGridAndAxes(SDL_Renderer* renderer, TTF_Font* font, const PlotRect& plot,
                     double xMin, double xMax, double yMin, double yMax);

} // namespace computer_graphics
