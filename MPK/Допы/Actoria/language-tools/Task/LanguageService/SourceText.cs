using System;

namespace LanguageService
{
    public class Position
    {
        public int Line, Character;
        public Position(int line, int character)
        {
            Line = line;
            Character = character;
        }
    }

    public class Range
    {
        public Position Start, End;
        public Range(Position start, Position end)
        {
            Start = start;
            End = end;
        }
    }

    public class Location
    {
        public string Uri;
        public Range Range;
        public Location(string uri, Range range)
        {
            Uri = uri;
            Range = range;
        }
    }

    public class SourceText
    {
        private string[] lines;
        private string text;

        public SourceText(string text)
        {
            this.text = text;
            lines = text.Split('\n');
        }

        public int LineCount
        {
            get { return lines.Length; }
        }

        public string Line(int line)
        {
            if (line < 0 || line >= lines.Length) return null;
            var l = lines[line];
            if (l.Length > 0 && l[l.Length - 1] == '\r')
                l = l.Substring(0, l.Length - 1);
            return l;
        }

        public int OffsetOf(Position p)
        {
            int offset = 0;
            for (int i = 0; i < p.Line && i < lines.Length; i++)
                offset += lines[i].Length;
            return offset + p.Character;
        }

        public Position PositionOf(int offset)
        {
            int line = 0;
            while (line < lines.Length && offset > lines[line].Length)
            {
                offset -= lines[line].Length;
                line++;
            }
            if (line >= lines.Length)
                return new Position(lines.Length - 1, lines[lines.Length - 1].Length);
            return new Position(line, offset);
        }

        public string Slice(Range r)
        {
            var start = OffsetOf(r.Start);
            var end = OffsetOf(r.End);
            return text.Substring(start, end - start);
        }
    }
}