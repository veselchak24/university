namespace PuzzleExperiment;

internal static class Board
{
    public const string Goal = "123456789ABCDEF0";
    private const string Tiles = "0123456789ABCDEF";

    public static bool IsValid(string state)
    {
        return state != null && state.Length == 16 && state.All(c => Tiles.Contains(c))
            && state.Distinct().Count() == 16;
    }

    public static string DirectionName(int direction)
    {
        return new[] { "вверх", "влево", "вниз", "вправо" }[direction];
    }

    public static IEnumerable<int> Moves(string state)
    {
        int blank = state.IndexOf('0');
        if (blank / 4 > 0) yield return 0;
        if (blank % 4 > 0) yield return 1;
        if (blank / 4 < 3) yield return 2;
        if (blank % 4 < 3) yield return 3;
    }

    public static string Move(string state, int direction)
    {
        if (!Moves(state).Contains(direction)) throw new ArgumentException("Недопустимый ход.");
        int blank = state.IndexOf('0');
        int[] offsets = { -4, -1, 4, 1 };
        char[] result = state.ToCharArray();
        int other = blank + offsets[direction];
        (result[blank], result[other]) = (result[other], result[blank]);
        return new string(result);
    }

    public static double[] Encode(string state, bool localFeatures)
    {
        double[] input = new double[localFeatures ? 260 : 256];
        for (int i = 0; i < 16; i++) input[i * 16 + Tiles.IndexOf(state[i])] = 1;
        if (localFeatures)
        {
            int blank = state.IndexOf('0');
            foreach (int direction in Moves(state))
            {
                string next = Move(state, direction);
                int tile = Tiles.IndexOf(next[blank]);
                int from = next.IndexOf('0'), goal = tile - 1;
                int before = Math.Abs(from / 4 - goal / 4) + Math.Abs(from % 4 - goal % 4);
                int after = Math.Abs(blank / 4 - goal / 4) + Math.Abs(blank % 4 - goal % 4);
                input[256 + direction] = before - after;
            }
        }
        return input;
    }

    public static string Scramble(Random random, int steps)
    {
        string state = Goal, previous = "";
        for (int i = 0; i < steps; i++)
        {
            string[] next = Moves(state).Select(d => Move(state, d)).Where(s => s != previous).ToArray();
            previous = state;
            state = next[random.Next(next.Length)];
        }
        return state;
    }
}
