#include "Expression.hpp"
#include "Plotter.hpp"
#include "Rasterizer.hpp"

#include <SDL.h>
#include <SDL_ttf.h>

#include <algorithm>
#include <cmath>
#include <cstdlib>
#include <iostream>
#include <memory>
#include <string>

namespace cg = computer_graphics;

namespace {
std::size_t previousCharacter(const std::string& text, std::size_t position) {
    if (position == 0) return 0;
    --position;
    while (position > 0 && (static_cast<unsigned char>(text[position]) & 0xC0) == 0x80) --position;
    return position;
}

std::size_t nextCharacter(const std::string& text, std::size_t position) {
    if (position == text.size()) return position;
    ++position;
    while (position < text.size() && (static_cast<unsigned char>(text[position]) & 0xC0) == 0x80) ++position;
    return position;
}

int textWidth(TTF_Font* font, const std::string& text, std::size_t length) {
    int width = 0, height = 0;
    TTF_SizeUTF8(font, text.substr(0, length).c_str(), &width, &height);
    return width;
}
}

int main(int argc, char** argv) {
    (void)argc; (void)argv;
    if (SDL_Init(SDL_INIT_VIDEO) != 0 || TTF_Init() != 0) {
        std::cerr << SDL_GetError() << '\n'; SDL_Quit(); return 1;
    }
    using Font = std::unique_ptr<TTF_Font, decltype(&TTF_CloseFont)>;
    Font font(TTF_OpenFont("C:/Windows/Fonts/arial.ttf", 16), TTF_CloseFont);
    SDL_Window* window = SDL_CreateWindow("График функции", SDL_WINDOWPOS_CENTERED,
        SDL_WINDOWPOS_CENTERED, 1000, 700, SDL_WINDOW_RESIZABLE);
    SDL_Renderer* renderer = window ? SDL_CreateRenderer(window, -1, SDL_RENDERER_ACCELERATED) : nullptr;
    if (!renderer && window) renderer = SDL_CreateRenderer(window, -1, SDL_RENDERER_SOFTWARE);
    if (!font || !renderer) {
        std::cerr << SDL_GetError() << '\n';
        if (renderer) SDL_DestroyRenderer(renderer);
        if (window) SDL_DestroyWindow(window);
        TTF_Quit(); SDL_Quit(); return 1;
    }

    std::string expression = "sin(x)", minText = "-10", maxText = "10";
    cg::PlotFunction function = [](double x) { return std::sin(x); };
    double xMin = -10, xMax = 10;
    bool functionValid = true, running = true;
    int focus = -1;
    std::size_t caret = 0;
    auto value = [&]() -> std::string& {
        switch (focus) {
        case 0: return expression;
        case 1: return minText;
        default: return maxText;
        }
    };
    auto apply = [&] {
        switch (focus) {
        case 0:
            if (auto parsed = cg::compileFunctionExpression(expression)) { function = *parsed; functionValid = true; }
            else functionValid = false;
            break;
        case 1:
        case 2: {
            char *end1, *end2;
            double a = std::strtod(minText.c_str(), &end1), b = std::strtod(maxText.c_str(), &end2);
            if (*end1 == '\0' && *end2 == '\0' && std::isfinite(a) && std::isfinite(b) && a < b && std::isfinite(b-a)) { xMin=a; xMax=b; }
            break;
        }
        default: break;
        }
    };
    while (running) {
        SDL_Event e;
        while (SDL_PollEvent(&e)) {
            switch (e.type) {
            case SDL_QUIT:
                running = false;
                break;
            case SDL_MOUSEBUTTONDOWN: {
                int w, h; SDL_GetRendererOutputSize(renderer, &w, &h);
                const int rw = std::max(120, (w-60)/2);
                const SDL_Rect boxes[]={{20,58,std::max(120,w-40),34},{20,128,rw,34},{40+rw,128,rw,34}};
                focus = -1;
                for (int i=0;i<3;++i) if (e.button.x>=boxes[i].x && e.button.x<boxes[i].x+boxes[i].w && e.button.y>=boxes[i].y && e.button.y<boxes[i].y+boxes[i].h) focus=i;
                if (focus>=0) {
                    SDL_StartTextInput();
                    std::string& text=value();
                    const int target=e.button.x-boxes[focus].x-8;
                    caret=0;
                    while(caret<text.size() && textWidth(font.get(),text,nextCharacter(text,caret))<target) caret=nextCharacter(text,caret);
                } else SDL_StopTextInput();
                break;
            }
            case SDL_TEXTINPUT:
                if (focus >= 0 && value().size() + SDL_strlen(e.text.text) <= 128) {
                    value().insert(caret, e.text.text);
                    caret += SDL_strlen(e.text.text);
                    apply();
                }
                break;
            case SDL_KEYDOWN: {
                const auto key=e.key.keysym.sym;
                switch (key) {
                case SDLK_ESCAPE:
                    if (focus >= 0) { focus = -1; SDL_StopTextInput(); }
                    else running = false;
                    break;
                case SDLK_TAB:
                    focus = (focus + 1) % 3;
                    caret = value().size();
                    SDL_StartTextInput();
                    break;
                case SDLK_RETURN:
                case SDLK_KP_ENTER:
                    focus = -1;
                    SDL_StopTextInput();
                    break;
                case SDLK_LEFT:
                    if (focus >= 0) caret = previousCharacter(value(), caret);
                    break;
                case SDLK_RIGHT:
                    if (focus >= 0) caret = nextCharacter(value(), caret);
                    break;
                case SDLK_HOME:
                    if (focus >= 0) caret = 0;
                    break;
                case SDLK_END:
                    if (focus >= 0) caret = value().size();
                    break;
                case SDLK_BACKSPACE:
                    if (focus >= 0 && caret > 0) {
                        const auto before = previousCharacter(value(), caret);
                        value().erase(before, caret - before);
                        caret = before;
                        apply();
                    }
                    break;
                case SDLK_DELETE:
                    if (focus >= 0 && caret < value().size()) {
                        value().erase(caret, nextCharacter(value(), caret) - caret);
                        apply();
                    }
                    break;
                case SDLK_a:
                    if (focus >= 0 && (SDL_GetModState() & KMOD_CTRL)) {
                        value().clear();
                        caret = 0;
                        apply();
                    }
                    break;
                default:
                    break;
                }
                break;
            }
            default:
                break;
            }
        }

        int width;
        int height;
        SDL_GetRendererOutputSize(renderer, &width, &height);
        cg::setDrawColor(renderer, cg::palette::background);
        SDL_RenderClear(renderer);

        SDL_Rect panel{0, 0, width, cg::kTopPanelHeight};
        cg::setDrawColor(renderer, cg::palette::panel);
        SDL_RenderFillRect(renderer, &panel);
        cg::drawText(renderer, font.get(), "График функции", 20, 10, cg::palette::text);

        const int rangeWidth = std::max(120, (width - 60) / 2);
        const SDL_Rect boxes[] = {
            {20, 58, std::max(120, width - 40), 34},
            {20, 128, rangeWidth, 34},
            {40 + rangeWidth, 128, rangeWidth, 34}
        };
        const char* labels[] = {
            functionValid ? "f(x)" : "Ошибка: неверная функция",
            "X от",
            "X до"
        };
        const std::string* values[] = {&expression, &minText, &maxText};

        for (int i = 0; i < 3; ++i) {
            const cg::Color labelColor = i == 0 && !functionValid
                ? cg::Color{255, 105, 105}
                : cg::palette::mutedText;
            cg::drawText(renderer, font.get(), labels[i], boxes[i].x, boxes[i].y - 22, labelColor);

            const cg::Color boxColor = focus == i ? cg::palette::accent : cg::palette::panelBorder;
            cg::setDrawColor(renderer, boxColor);
            SDL_RenderFillRect(renderer, &boxes[i]);
            SDL_RenderDrawRect(renderer, &boxes[i]);
            cg::drawText(renderer, font.get(), *values[i], boxes[i].x + 8, boxes[i].y + 7,
                         cg::palette::text, boxes[i].w - 16);

            if (focus == i && (SDL_GetTicks() / 500) % 2 == 0) {
                const int caretX = boxes[i].x + 8 + textWidth(font.get(), *values[i], caret);
                cg::setDrawColor(renderer, cg::palette::text);
                SDL_RenderDrawLine(renderer, caretX, boxes[i].y + 6, caretX, boxes[i].y + 27);
            }
        }

        const auto plot = cg::makePlotRect(width, height);
        const auto [yMin, yMax] = cg::findYBounds(function, xMin, xMax, std::max(512, plot.width * 4));
        cg::drawGridAndAxes(renderer, font.get(), plot, xMin, xMax, yMin, yMax);
        cg::drawFunction(renderer, function, xMin, xMax, plot, yMin, yMax);
        SDL_RenderPresent(renderer);
    }
    SDL_DestroyRenderer(renderer); SDL_DestroyWindow(window); TTF_Quit(); SDL_Quit(); return 0;
}
