#include "Plotter.hpp"

#include "Rasterizer.hpp"

#include <algorithm>
#include <cmath>
#include <limits>
#include <sstream>

namespace computer_graphics {
namespace {

std::string formatNumber(double value) {
    std::ostringstream output;
    output.precision(6);
    output << std::defaultfloat << value;
    return output.str();
}

double calculateNiceStep(double range, int targetIntervals) {
    const double rawStep = range / static_cast<double>(std::max(1, targetIntervals));
    const double magnitude = std::pow(10.0, std::floor(std::log10(rawStep)));
    const double normalizedStep = rawStep / magnitude;

    double niceMultiplier = 1.0;
    if (normalizedStep > 1.0 && normalizedStep <= 2.0) niceMultiplier = 2.0;
    else if (normalizedStep > 2.0 && normalizedStep <= 5.0) niceMultiplier = 5.0;
    else if (normalizedStep > 5.0) niceMultiplier = 10.0;
    return niceMultiplier * magnitude;
}

} // namespace

PlotRect makePlotRect(int width, int height) {
    constexpr int left = 74;
    constexpr int right = 26;
    constexpr int top = kTopPanelHeight + 30;
    constexpr int bottom = 48;
    return {left, top, std::max(1, width - left - right), std::max(1, height - top - bottom)};
}

std::pair<double, double> findYBounds(PlotFunction function, double xMin, double xMax, int sampleCount) {
    double yMin = std::numeric_limits<double>::infinity();
    double yMax = -std::numeric_limits<double>::infinity();
    const double xSpan = xMax - xMin;

    for (int index = 0; index <= sampleCount; ++index) {
        const double ratio = static_cast<double>(index) / static_cast<double>(sampleCount);
        const double x = xMin + ratio * xSpan;
        const double y = function(x);
        if (!std::isfinite(y)) {
            continue;
        }
        yMin = std::min(yMin, y);
        yMax = std::max(yMax, y);
    }

    if (!std::isfinite(yMin) || !std::isfinite(yMax)) {
        return {-1.0, 1.0};
    }

    if (yMin == yMax) {
        const double padding = std::max(1.0, std::abs(yMin) * 0.05);
        return {yMin - padding, yMax + padding};
    }

    const double padding = (yMax - yMin) * 0.05;
    return {yMin - padding, yMax + padding};
}

int mapX(double x, double xMin, double xMax, const PlotRect& plot) {
    const double ratio = (x - xMin) / (xMax - xMin);
    return plot.left + static_cast<int>(std::lround(ratio * static_cast<double>(plot.width - 1)));
}

int mapY(double y, double yMin, double yMax, const PlotRect& plot) {
    const double ratio = (y - yMin) / (yMax - yMin);
    return plot.top + plot.height - 1 - static_cast<int>(std::lround(ratio * static_cast<double>(plot.height - 1)));
}

void drawFunction(SDL_Renderer* renderer, PlotFunction function, double xMin, double xMax,
                  const PlotRect& plot, double yMin, double yMax) {
    const int sampleCount = std::max(512, plot.width * 4);
    const double xSpan = xMax - xMin;
    bool previousValid = false;
    int previousX = 0;
    int previousY = 0;

    setDrawColor(renderer, palette::graph);
    for (int index = 0; index <= sampleCount; ++index) {
        const double ratio = static_cast<double>(index) / static_cast<double>(sampleCount);
        const double x = xMin + ratio * xSpan;
        const double y = function(x);
        if (!std::isfinite(y)) {
            previousValid = false;
            continue;
        }

        const int pixelX = mapX(x, xMin, xMax, plot);
        const int pixelY = mapY(std::clamp(y, yMin, yMax), yMin, yMax, plot);
        if (previousValid) {
            drawLine(renderer, previousX, previousY, pixelX, pixelY);
        } else {
            putPixel(renderer, pixelX, pixelY);
        }
        previousX = pixelX;
        previousY = pixelY;
        previousValid = true;
    }
}

void drawGridAndAxes(SDL_Renderer* renderer, TTF_Font* font, const PlotRect& plot,
                     double xMin, double xMax, double yMin, double yMax) {
    constexpr int gridDivisions = 6;
    constexpr int targetXTickSpacing = 100;
    const double xStep = calculateNiceStep(xMax - xMin,
                                           std::max(1, plot.width / targetXTickSpacing));
    setDrawColor(renderer, palette::grid);

    for (int index = 0; index <= gridDivisions; ++index) {
        const double ratio = static_cast<double>(index) / gridDivisions;
        const int y = plot.top + static_cast<int>(std::lround(ratio * (plot.height - 1)));
        drawLine(renderer, plot.left, y, plot.left + plot.width - 1, y);

        const double yValue = yMax - ratio * (yMax - yMin);
        drawText(renderer, font, formatNumber(yValue), 4, y - 9,
                 palette::mutedText, plot.left - 10);
    }

    const double firstTick = std::ceil(xMin / xStep) * xStep;
    const int tickCount = static_cast<int>(std::floor((xMax - firstTick) / xStep)) + 1;
    for (int index = 0; index < tickCount; ++index) {
        const double xValue = firstTick + static_cast<double>(index) * xStep;
        const int x = mapX(xValue, xMin, xMax, plot);
        drawLine(renderer, x, plot.top, x, plot.top + plot.height - 1);
        drawText(renderer, font, formatNumber(xValue), x - 28,
                 plot.top + plot.height + 8, palette::mutedText);
    }

    setDrawColor(renderer, palette::axis);
    int xAxisY = plot.top + plot.height - 1;
    if (yMin <= 0.0 && yMax >= 0.0) {
        xAxisY = mapY(0.0, yMin, yMax, plot);
    }
    int yAxisX = plot.left;
    if (xMin <= 0.0 && xMax >= 0.0) {
        yAxisX = mapX(0.0, xMin, xMax, plot);
    }
    drawLine(renderer, plot.left, xAxisY, plot.left + plot.width - 1, xAxisY);
    drawLine(renderer, yAxisX, plot.top, yAxisX, plot.top + plot.height - 1);
}

} // namespace computer_graphics
