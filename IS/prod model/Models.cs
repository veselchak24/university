namespace ProductionModel;

internal sealed record Fact(
    string Id,
    string Text,
    bool IsObservation,
    double Confidence);

internal sealed record Rule(
    string Id,
    string[] Premises,
    string Conclusion,
    double Confidence,
    string Explanation);

internal sealed record InferenceStep(
    Rule Rule,
    int Depth,
    double[] PremiseConfidences,
    double Support,
    double CombinedConfidence);

internal sealed record InferenceResult(
    Dictionary<string, double> Confidence,
    Dictionary<string, InferenceStep> FirstProof,
    List<InferenceStep> Steps);
