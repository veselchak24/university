namespace ProductionModel;

internal sealed class InferenceEngine(IReadOnlyList<Rule> rules)
{
    public InferenceResult Infer(
        IReadOnlyDictionary<string, double> evidence,
        bool useConfidence,
        IEnumerable<Rule>? candidates = null)
    {
        var activeRules = (candidates ?? rules).ToArray();
        var confidence = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        var depths = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var ancestors = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
        var firstProof = new Dictionary<string, InferenceStep>(StringComparer.OrdinalIgnoreCase);
        var steps = new List<InferenceStep>();
        var fired = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var contributions = new Dictionary<string, Dictionary<string, double>>(StringComparer.OrdinalIgnoreCase);

        foreach (var (id, value) in evidence)
        {
            if (useConfidence && value == 0) continue;
            confidence[id] = useConfidence ? value : 1;
            depths[id] = 0;
            ancestors[id] = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { id };
        }

        bool changed;
        do
        {
            changed = false;
            foreach (var rule in activeRules)
            {
                if ((!useConfidence && fired.Contains(rule.Id)) || rule.Premises.Any(id => !confidence.ContainsKey(id))) continue;
                if (!useConfidence) fired.Add(rule.Id);

                if (!useConfidence && confidence.ContainsKey(rule.Conclusion)) continue;

                if (rule.Premises.Any(id => ancestors[id].Contains(rule.Conclusion))) continue;

                var premiseValues = rule.Premises.Select(id => confidence[id]).ToArray();
                var support = useConfidence ? premiseValues.Min() * rule.Confidence : 1;
                if (support <= 0) continue;

                double combined = 1;
                if (useConfidence)
                {
                    if (!contributions.TryGetValue(rule.Conclusion, out var byRule))
                    {
                        byRule = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
                        contributions[rule.Conclusion] = byRule;
                    }
                    if (byRule.TryGetValue(rule.Id, out var previous) && support <= previous + 1e-12) continue;
                    byRule[rule.Id] = support;
                    combined = evidence.GetValueOrDefault(rule.Conclusion);
                    foreach (var value in byRule.Values) combined += value * (1 - combined);
                }
                var depth = 1 + rule.Premises.Max(id => depths[id]);
                var step = new InferenceStep(rule, depth, premiseValues, support, combined);

                if (!ancestors.TryGetValue(rule.Conclusion, out var dependencies))
                {
                    dependencies = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { rule.Conclusion };
                    ancestors[rule.Conclusion] = dependencies;
                }
                foreach (var id in rule.Premises) dependencies.UnionWith(ancestors[id]);
                confidence[rule.Conclusion] = combined;
                depths[rule.Conclusion] = Math.Max(depths.GetValueOrDefault(rule.Conclusion), depth);
                firstProof.TryAdd(rule.Conclusion, step);
                steps.Add(step);
                changed = true;
            }
        } while (changed);

        return new InferenceResult(confidence, firstProof, steps);
    }

    public InferenceResult InferBackward(IReadOnlyDictionary<string, double> evidence, string target)
    {
        var goals = new Stack<string>();
        var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var selected = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        goals.Push(target);
        while (goals.TryPop(out var goal))
        {
            if (!visited.Add(goal) || evidence.ContainsKey(goal)) continue;
            foreach (var rule in rules.Where(rule => string.Equals(rule.Conclusion, goal, StringComparison.OrdinalIgnoreCase)))
            {
                selected.Add(rule.Id);
                foreach (var premise in rule.Premises) goals.Push(premise);
            }
        }

        var result = Infer(evidence, false, rules.Where(rule => selected.Contains(rule.Id)));
        if (!result.FirstProof.ContainsKey(target))
            return result with { Steps = [] };

        var needed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        goals.Push(target);
        while (goals.TryPop(out var fact))
        {
            if (!result.FirstProof.TryGetValue(fact, out var step) || !needed.Add(step.Rule.Id)) continue;
            foreach (var premise in step.Rule.Premises) goals.Push(premise);
        }
        return result with { Steps = result.Steps.Where(step => needed.Contains(step.Rule.Id)).ToList() };
    }
}
