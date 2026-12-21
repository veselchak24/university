namespace PuzzleExperiment;

/// <summary>Позиция пятнашек и допустимые перемещения пустой клетки.</summary>
internal static class Board
{
    public const string Goal = "123456789ABCDEF0"; // Целевая позиция.
    private const string Tiles = "0123456789ABCDEF"; // Код каждой плитки.

    /// <summary>Проверяет запись позиции в шестнадцатеричном виде.</summary>
    public static bool IsValid(string state)
    {
        return state != null && state.Length == 16 && state.All(c => Tiles.Contains(c))
            && state.Distinct().Count() == 16; // Каждая плитка встречается ровно один раз.
    }

    /// <summary>Переводит номер хода в название направления пустой клетки.</summary>
    public static string DirectionName(int direction)
    {
        return new[] { "вверх", "влево", "вниз", "вправо" }[direction]; // Порядок совпадает с Oracle.
    }

    /// <summary>Возвращает допустимые направления в порядке up, left, down, right.</summary>
    public static IEnumerable<int> Moves(string state)
    {
        int blank = state.IndexOf('0'); // Индекс пустой клетки.
        if (blank / 4 > 0) yield return 0; // Сверху есть соседняя клетка.
        if (blank % 4 > 0) yield return 1; // Слева есть соседняя клетка.
        if (blank / 4 < 3) yield return 2; // Снизу есть соседняя клетка.
        if (blank % 4 < 3) yield return 3; // Справа есть соседняя клетка.
    }

    /// <summary>Применяет допустимый ход к копии позиции.</summary>
    public static string Move(string state, int direction)
    {
        if (!Moves(state).Contains(direction)) throw new ArgumentException("Недопустимый ход."); // Проверяем границы.
        int blank = state.IndexOf('0'); // Пустая клетка меняется с соседом.
        int[] offsets = { -4, -1, 4, 1 }; // Порядок совпадает с C++.
        char[] result = state.ToCharArray(); // Исходная позиция остаётся неизменной.
        int other = blank + offsets[direction]; // Находим перемещаемую плитку.
        (result[blank], result[other]) = (result[other], result[blank]); // Меняем клетки местами.
        return new string(result); // Возвращаем новую позицию.
    }

    /// <summary>Кодирует каждую клетку вектором из 16 значений.</summary>
    public static double[] Encode(string state, bool localFeatures)
    {
        double[] input = new double[localFeatures ? 260 : 256]; // Дополнительные входы описывают соседние ходы.
        for (int i = 0; i < 16; i++) input[i * 16 + Tiles.IndexOf(state[i])] = 1; // Отмечаем номер плитки.
        if (localFeatures)
        {
            int blank = state.IndexOf('0'); // Находим пустую клетку.
            foreach (int direction in Moves(state))
            {
                string next = Move(state, direction); // Проверяем изменение после хода.
                int tile = Tiles.IndexOf(next[blank]); // Цель плитки определяется её номером.
                int from = next.IndexOf('0'), goal = tile - 1; // Исходная и целевая клетки плитки.
                int before = Math.Abs(from / 4 - goal / 4) + Math.Abs(from % 4 - goal % 4); // Расстояние до хода.
                int after = Math.Abs(blank / 4 - goal / 4) + Math.Abs(blank % 4 - goal % 4); // Расстояние после хода.
                input[256 + direction] = before - after; // Изменение манхэттенского расстояния.
            }
        }
        return input;
    }

    /// <summary>Получает решаемую позицию случайным проходом от цели.</summary>
    public static string Scramble(Random random, int steps)
    {
        string state = Goal, previous = ""; // Запрещаем немедленный обратный ход.
        for (int i = 0; i < steps; i++) // Выполняем заданное число случайных ходов.
        {
            string[] next = Moves(state).Select(d => Move(state, d)).Where(s => s != previous).ToArray(); // Исключаем возврат.
            previous = state; // Запоминаем позицию до хода.
            state = next[random.Next(next.Length)]; // Выбираем следующую позицию.
        }
        return state; // Все переходы допустимы, поэтому позиция решаема.
    }
}
