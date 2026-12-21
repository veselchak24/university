#include "Rasterizer.hpp"

#include <algorithm>
#include <memory>
#include <string>

namespace computer_graphics {
namespace {

struct TextureDeleter {
    void operator()(SDL_Texture* texture) const { SDL_DestroyTexture(texture); }
};

struct SurfaceDeleter {
    void operator()(SDL_Surface* surface) const { SDL_FreeSurface(surface); }
};

using TexturePtr = std::unique_ptr<SDL_Texture, TextureDeleter>;
using SurfacePtr = std::unique_ptr<SDL_Surface, SurfaceDeleter>;

} // namespace

void setDrawColor(SDL_Renderer* renderer, Color color) {
    SDL_SetRenderDrawColor(renderer, color.red, color.green, color.blue, color.alpha);
}

void putPixel(SDL_Renderer* renderer, int x, int y) {
    SDL_RenderDrawPoint(renderer, x, y);
}

void drawLine(SDL_Renderer* renderer, int x0, int y0, int x1, int y1) {
    const int dx = std::abs(x1 - x0);
    const int sx = x0 < x1 ? 1 : -1;
    const int dy = -std::abs(y1 - y0);
    const int sy = y0 < y1 ? 1 : -1;
    int error = dx + dy;

    while (true) {
        putPixel(renderer, x0, y0);
        if (x0 == x1 && y0 == y1) {
            break;
        }
        const int doubledError = 2 * error;
        if (doubledError >= dy) {
            error += dy;
            x0 += sx;
        }
        if (doubledError <= dx) {
            error += dx;
            y0 += sy;
        }
    }
}

void drawText(SDL_Renderer* renderer, TTF_Font* font, std::string_view text,
              int x, int y, Color color, int maxWidth) {
    if (text.empty()) {
        return;
    }

    const std::string ownedText(text);
    const SDL_Color sdlColor{color.red, color.green, color.blue, color.alpha};
    SurfacePtr surface(TTF_RenderUTF8_Blended(font, ownedText.c_str(), sdlColor));
    if (!surface) {
        return;
    }

    TexturePtr texture(SDL_CreateTextureFromSurface(renderer, surface.get()));
    if (!texture) {
        return;
    }

    int textWidth = 0;
    int textHeight = 0;
    if (SDL_QueryTexture(texture.get(), nullptr, nullptr, &textWidth, &textHeight) != 0) {
        return;
    }
    if (maxWidth > 0) {
        textWidth = std::min(textWidth, maxWidth);
    }

    const SDL_Rect destination{x, y, textWidth, textHeight};
    SDL_RenderCopy(renderer, texture.get(), nullptr, &destination);
}

} // namespace computer_graphics
