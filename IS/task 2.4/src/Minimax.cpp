#include "Minimax.hpp"

#include <algorithm>
#include <limits>
#include <stdexcept>

namespace {
// Рекурсивно вычисляет minimax-оценку поддерева с alpha-beta отсечением.
int evaluate(int level, std::size_t firstLeaf, int depth, int branchingFactor,
             const std::vector<int>& scores, int alpha, int beta, std::size_t& visited) {
    // Учитываем каждый просмотренный узел дерева.
    ++visited;
    // На конечном уровне используем заранее заданную оценку листа.
    if (level == depth) {
        return scores[firstLeaf];
    }

    // Рассчитываем расстояние в массиве листьев между соседними дочерними поддеревьями.
    const std::size_t childSpan = [&] {
        // На один лист приходится блок размером в один.
        std::size_t span = 1;
        // Умножаем на фактор ветвления за каждый оставшийся уровень.
        for (int i = level + 1; i < depth; ++i) {
            span *= static_cast<std::size_t>(branchingFactor);
        }
        // Возвращаем шаг между началами соседних поддеревьев.
        return span;
    }();

    // Первый, третий и остальные чётные уровни выбирают максимум; нечётные — минимум.
    const bool maximizing = (level % 2 == 0);
    // Инициализируем оценку наихудшим значением для выбранной операции max/min.
    int best = maximizing ? std::numeric_limits<int>::min() : std::numeric_limits<int>::max();
    // Последовательно оцениваем всех детей текущего узла.
    for (int child = 0; child < branchingFactor; ++child) {
        // Находим индекс первого листа дочернего поддерева во входном массиве оценок.
        const auto childIndex = firstLeaf + static_cast<std::size_t>(child) * childSpan;
        // Рекурсивно получаем minimax-значение дочернего поддерева.
        const int value = evaluate(level + 1, childIndex, depth, branchingFactor,
                                   scores, alpha, beta, visited);
        // На max-уровне выбираем больший результат и обновляем alpha.
        if (maximizing) {
            best = std::max(best, value);
            alpha = std::max(alpha, best);
        // На min-уровне выбираем меньший результат и обновляем beta.
        } else {
            best = std::min(best, value);
            beta = std::min(beta, best);
        }
        // Остальные дети не повлияют на ответ родителя, если окно уже пересеклось.
        if (alpha >= beta) {
            break;
        }
    }
    // Передаём выбранную оценку вверх по дереву.
    return best;
}
}

// Проверяет форму дерева и запускает minimax от корня.
MinimaxResult solveMinimax(int depth, int branchingFactor, const std::vector<int>& leafScores) {
    // Требуем положительные глубину и число детей у каждого узла.
    if (depth <= 0 || branchingFactor <= 0) {
        throw std::invalid_argument("Глубина и ветвление должны быть положительными.");
    }
    // Вычисляем ожидаемое количество листьев B^D.
    std::size_t expected = 1;
    // Умножаем число листьев на фактор ветвления для каждого уровня.
    for (int i = 0; i < depth; ++i) {
        expected *= static_cast<std::size_t>(branchingFactor);
    }
    if (leafScores.size() != expected) {
        throw std::invalid_argument("Количество оценок листьев не равно B^D.");
    }

    // Формируем результат и считаем посещения при оценке дерева от корня.
    MinimaxResult result;
    result.score = evaluate(0, 0, depth, branchingFactor, leafScores,
                            std::numeric_limits<int>::min(),
                            std::numeric_limits<int>::max(), result.visitedNodes);
    return result;
}
