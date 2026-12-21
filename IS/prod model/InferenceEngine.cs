namespace ProductionModel;

// Переданные правила используются во всех режимах вывода.
internal sealed class InferenceEngine(IReadOnlyList<Rule> rules)
{
    // В обычном режиме правило применяется один раз. В режиме CF учитываем усиление посылок.
    public InferenceResult Infer(
        IReadOnlyDictionary<string, double> evidence,
        bool useConfidence,
        IEnumerable<Rule>? candidates = null)
    {
        // Материализуем набор один раз, поскольку проходы повторяются.
        var activeRules = (candidates ?? rules).ToArray();
        // Все таблицы ID нечувствительны к регистру.
        var confidence = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        // Глубина исходных наблюдений равна нулю.
        var depths = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        // Зависимости нужны для обнаружения замкнутых цепочек.
        var ancestors = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
        // Первое доказательство используется при выборе цепочки для цели.
        var firstProof = new Dictionary<string, InferenceStep>(StringComparer.OrdinalIgnoreCase);
        // Порядок списка соответствует фактическому порядку применения правил.
        var steps = new List<InferenceStep>();
        // Запоминаем рассмотренные применимые правила для остановки циклов.
        var fired = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        // Для каждого заключения храним последний вклад каждого правила.
        var contributions = new Dictionary<string, Dictionary<string, double>>(StringComparer.OrdinalIgnoreCase);

        // Начальное состояние рабочей памяти составляют наблюдения.
        foreach (var (id, value) in evidence)
        {
            // Нулевая уверенность не даёт свидетельства в режиме коэффициентов.
            if (useConfidence && value == 0) continue;
            // В обычном режиме каждое наблюдение считается известным.
            confidence[id] = useConfidence ? value : 1;
            // Наблюдения находятся в нулевом слое.
            depths[id] = 0;
            // Исходный факт зависит только от себя.
            ancestors[id] = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { id };
        }

        // Повторяем проходы, пока появляются новые применения.
        bool changed;
        do
        {
            // В начале прохода изменений ещё нет.
            changed = false;
            foreach (var rule in activeRules)
            {
                // Пропускаем правила с неизвестными посылками и уже применённые обычные правила.
                if ((!useConfidence && fired.Contains(rule.Id)) || rule.Premises.Any(id => !confidence.ContainsKey(id))) continue;
                // В обычном режиме повторное применение не добавляет сведений.
                if (!useConfidence) fired.Add(rule.Id);

                // В обычном режиме для факта достаточно первого доказательства.
                if (!useConfidence && confidence.ContainsKey(rule.Conclusion)) continue;

                // Не усиливаем заключение через цепочку, уже зависящую от него.
                if (rule.Premises.Any(id => ancestors[id].Contains(rule.Conclusion))) continue;

                // Снимок значений сохраняется для объяснения шага.
                var premiseValues = rule.Premises.Select(id => confidence[id]).ToArray();
                // Поддержка конъюнкции определяется самой слабой посылкой.
                var support = useConfidence ? premiseValues.Min() * rule.Confidence : 1;
                // Нулевой вклад не добавляет подтверждения.
                if (support <= 0) continue;

                // Пересчитываем вклад правила при усилении его посылок.
                double combined = 1;
                if (useConfidence)
                {
                    if (!contributions.TryGetValue(rule.Conclusion, out var byRule))
                    {
                        byRule = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
                        contributions[rule.Conclusion] = byRule;
                    }
                    // Повторное срабатывание заменяет вклад и не учитывается дважды.
                    if (byRule.TryGetValue(rule.Id, out var previous) && support <= previous + 1e-12) continue;
                    byRule[rule.Id] = support;
                    // Начинаем с исходного наблюдения, если заключение было известно заранее.
                    combined = evidence.GetValueOrDefault(rule.Conclusion);
                    foreach (var value in byRule.Values) combined += value * (1 - combined);
                }
                // Глубина шага на единицу больше максимальной глубины посылок.
                var depth = 1 + rule.Premises.Max(id => depths[id]);
                // Фиксируем данные для последующего объяснения.
                var step = new InferenceStep(rule, depth, premiseValues, support, combined);

                // Объединяем зависимости всех подтверждений для проверки циклов.
                if (!ancestors.TryGetValue(rule.Conclusion, out var dependencies))
                {
                    // Новое заключение сначала зависит от самого себя.
                    dependencies = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { rule.Conclusion };
                    ancestors[rule.Conclusion] = dependencies;
                }
                // Добавляем зависимости каждой посылки.
                foreach (var id in rule.Premises) dependencies.UnionWith(ancestors[id]);
                // Обновляем рабочую память и сохраняем объяснение.
                confidence[rule.Conclusion] = combined;
                // При нескольких подтверждениях сохраняем наибольшую глубину.
                depths[rule.Conclusion] = Math.Max(depths.GetValueOrDefault(rule.Conclusion), depth);
                // Первое доказательство достаточно для обычного вывода.
                firstProof.TryAdd(rule.Conclusion, step);
                // Все срабатывания нужны для объяснения коэффициентов.
                steps.Add(step);
                // Новые факты могут сделать применимыми другие правила.
                changed = true;
            }
        } while (changed);

        // Возвращаем факты, первые доказательства и историю применения.
        return new InferenceResult(confidence, firstProof, steps);
    }

    // Сначала собираем правила, достижимые от цели по обратным связям.
    public InferenceResult InferBackward(IReadOnlyDictionary<string, double> evidence, string target)
    {
        // Стек заменяет рекурсивный обход графа зависимостей.
        var goals = new Stack<string>();
        // Посещённые цели защищают обход от циклов.
        var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        // Запоминаем правила, потенциально ведущие к цели.
        var selected = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        // Начинаем обход с запроса пользователя.
        goals.Push(target);
        while (goals.TryPop(out var goal))
        {
            // Известную или уже посещённую цель раскрывать не нужно.
            if (!visited.Add(goal) || evidence.ContainsKey(goal)) continue;
            // Ищем правила, заключение которых совпадает с целью.
            foreach (var rule in rules.Where(rule => string.Equals(rule.Conclusion, goal, StringComparison.OrdinalIgnoreCase)))
            {
                // Сохраняем правило для последующей проверки достижимости.
                selected.Add(rule.Id);
                // Каждая посылка становится следующей проверяемой целью.
                foreach (var premise in rule.Premises) goals.Push(premise);
            }
        }

        // Насыщение выбранных правил проверяет, какие ветви действительно доказуемы.
        var result = Infer(evidence, false, rules.Where(rule => selected.Contains(rule.Id)));
        // Без доказательства объяснять нечего.
        if (!result.FirstProof.ContainsKey(target))
            return result with { Steps = [] };

        // Оставляем только предков выбранного доказательства цели.
        var needed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        // Повторно обходим только выбранное доказательство.
        goals.Push(target);
        while (goals.TryPop(out var fact))
        {
            // Исходные факты не имеют правил, повторные шаги пропускаем.
            if (!result.FirstProof.TryGetValue(fact, out var step) || !needed.Add(step.Rule.Id)) continue;
            // Проверяем основания найденного шага.
            foreach (var premise in step.Rule.Premises) goals.Push(premise);
        }
        // Сохраняем исходный порядок применения нужных правил.
        return result with { Steps = result.Steps.Where(step => needed.Contains(step.Rule.Id)).ToList() };
    }
}
