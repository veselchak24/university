using System;
using System.Collections.Generic;

namespace LanguageService
{
    public class Position
    {
        public int Line, Character;
        public Position(int line, int character) { Line = line; Character = character; }
    }
    public class Range
    {
        public Position Start, End;
        public Range(Position start, Position end) { Start = start; End = end; }
    }
    public class Location
    {
        public string Uri;
        public Range Range;
        public Location(string uri, Range range) { Uri = uri; Range = range; }
    }
    public class SourceText
    {
        public string Text { get; }
        private readonly List<int> starts = new List<int> { 0 };
        public SourceText(string text)
        {
            Text = text ?? "";
            for (int i = 0; i < Text.Length; i++)
                if (Text[i] == '\n') starts.Add(i + 1);
        }
        public int LineCount => starts.Count;
        public string Line(int line)
        {
            if (line < 0 || line >= starts.Count) return null;
            int end = line + 1 < starts.Count ? starts[line + 1] - 1 : Text.Length;
            return Text.Substring(starts[line], end - starts[line]).TrimEnd('\r');
        }
        public int OffsetOf(Position p)
        {
            if (p.Line < 0 || p.Line >= starts.Count) throw new ArgumentOutOfRangeException(nameof(p));
            int length = Line(p.Line).Length;
            if (p.Character < 0 || p.Character > length) throw new ArgumentOutOfRangeException(nameof(p));
            return starts[p.Line] + p.Character;
        }
        public Position PositionOf(int offset)
        {
            if (offset < 0 || offset > Text.Length) throw new ArgumentOutOfRangeException(nameof(offset));
            int index = starts.BinarySearch(offset);
            if (index < 0) index = ~index - 1;
            return new Position(index, Math.Min(offset - starts[index], Line(index).Length));
        }
        public Range Span(int start, int end) => new Range(PositionOf(start), PositionOf(end));
        public string Slice(Range r) => Text.Substring(OffsetOf(r.Start), OffsetOf(r.End) - OffsetOf(r.Start));
    }
}