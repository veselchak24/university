namespace ProductionModel;

// Факт описывает наблюдение или выводимое утверждение.
internal sealed record Fact(
    string Id,             // Ссылка на факт в правилах.
    string Text,           // Описание для пользователя.
    bool IsObservation,    // Разрешено ли вводить факт вручную.
    double Confidence);    // Коэффициент по умолчанию.

// Правило связывает все посылки с одним заключением.
internal sealed record Rule(
    string Id,             // Идентификатор для объяснения вывода.
    string[] Premises,      // ID обязательных посылок.
    string Conclusion,      // ID получаемого факта.
    double Confidence,      // Вес правила.
    string Explanation);   // Пояснение предметной связи.

// Шаг хранит значения на момент срабатывания, чтобы объяснение не менялось позднее.
internal sealed record InferenceStep(
    Rule Rule,                      // Применённое правило.
    int Depth,                      // Число слоёв от наблюдений.
    double[] PremiseConfidences,     // Значения посылок при срабатывании.
    double Support,                 // Вклад текущего правила.
    double CombinedConfidence);     // Уверенность после добавления вклада.

// Результат содержит рабочую память и сведения для объяснения.
internal sealed record InferenceResult(
    Dictionary<string, double> Confidence,         // Известные факты и их значения.
    Dictionary<string, InferenceStep> FirstProof,   // Первое доказательство факта.
    List<InferenceStep> Steps);                     // Шаги в порядке применения.
