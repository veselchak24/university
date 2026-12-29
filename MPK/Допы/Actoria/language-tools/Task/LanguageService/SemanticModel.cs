using System;
using System.Collections.Generic;
using System.Linq;
using ProgramTree;

namespace LanguageService
{
    public class SemanticModel
    {
        private sealed class Token
        {
            public string Text;
            public int Start, End;
            public bool Identifier;
        }
        private sealed class ScopeSpan
        {
            public Scope Scope;
            public int Start, End;
            public bool IsCase;
        }
        private static readonly HashSet<string> Keywords = new HashSet<string>(
            "actor receive case send spawn self become stop module import export supervise strategy child restart try catch fn let if then else type match and or not".Split(' '));
        private readonly SourceText text;
        private readonly List<ScopeSpan> scopes = new List<ScopeSpan>();
        private readonly Dictionary<Symbol, List<Range>> references = new Dictionary<Symbol, List<Range>>();
        private readonly List<(Range range, string name)> undefined = new List<(Range, string)>();
        private readonly List<Symbol> duplicates = new List<Symbol>();
        private readonly Dictionary<Symbol, int> initializerEnds = new Dictionary<Symbol, int>();
        private readonly List<Range> magicNumbers = new List<Range>();
        private readonly List<Range> complexExpressions = new List<Range>();
        public IEnumerable<Range> MagicNumbers => magicNumbers;
        public IEnumerable<Range> ComplexExpressions => complexExpressions;
        public IEnumerable<Symbol> Declarations => references.Keys;
        public IEnumerable<(Range range, string name)> Undefined => undefined;
        public IEnumerable<Symbol> Duplicates => duplicates;

        public SemanticModel(BlockNode root, SourceText text)
        {
            this.text = text;
            Build();
        }

        private List<Token> Tokenize()
        {
            string s = text.Text;
            var result = new List<Token>();
            int i = 0;
            while (i < s.Length)
            {
                if (char.IsWhiteSpace(s[i])) { i++; continue; }
                if (s[i] == '%') { while (i < s.Length && s[i] != '\n') i++; continue; }
                if (i + 1 < s.Length && s[i] == '{' && s[i + 1] == '-')
                {
                    i += 2; int depth = 1;
                    while (i < s.Length && depth > 0)
                    {
                        if (i + 1 < s.Length && s[i] == '{' && s[i + 1] == '-') { depth++; i += 2; }
                        else if (i + 1 < s.Length && s[i] == '-' && s[i + 1] == '}') { depth--; i += 2; }
                        else i++;
                    }
                    continue;
                }
                int start = i;
                if (s[i] == '"')
                {
                    i++;
                    while (i < s.Length && s[i] != '"')
                    {
                        if (s[i] == '\\' && i + 1 < s.Length) i += 2;
                        else i++;
                    }
                    if (i < s.Length) i++;
                }
                else if (char.IsLetter(s[i]) || s[i] == '_')
                {
                    i++;
                    while (i < s.Length && (char.IsLetterOrDigit(s[i]) || s[i] == '_')) i++;
                    string word = s.Substring(start, i - start);
                    result.Add(new Token { Text = word, Start = start, End = i, Identifier = !Keywords.Contains(word) });
                    continue;
                }
                else if (char.IsDigit(s[i]))
                {
                    i++;
                    while (i < s.Length && char.IsDigit(s[i])) i++;
                }
                else i++;
                result.Add(new Token { Text = s.Substring(start, i - start), Start = start, End = i });
            }
            return result;
        }

        private void Build()
        {
            var tokens = Tokenize();
            var root = new Scope(0, ScopeKind.Program, null);
            scopes.Add(new ScopeSpan { Scope = root, Start = 0, End = text.Text.Length });
            Scope current = root;
            int statementStart = 0, operators = 0;
            bool letStatement = false;
            for (int j = 0; j <= tokens.Count; j++)
            {
                string word = j == tokens.Count ? ";" : tokens[j].Text;
                if (word == ";" || word == "{" || word == "}")
                {
                    if (operators > 6 && j > statementStart)
                        complexExpressions.Add(text.Span(tokens[statementStart].Start, tokens[j - 1].End));
                    statementStart = j + 1; operators = 0; letStatement = false;
                }
                else
                {
                    if (j == statementStart) letStatement = word == "let";
                    if (!letStatement && char.IsDigit(word[0]))
                        magicNumbers.Add(text.Span(tokens[j].Start, tokens[j].End));
                    if ("+-*/<>=!".Contains(word) || word == "and" || word == "or") operators++;
                }
            }
            var spans = new Stack<ScopeSpan>();
            spans.Push(scopes[0]);
            bool pattern = false, patternName = false;
            void Open(int offset, bool isCase)
            {
                var child = new Scope(scopes.Count, ScopeKind.Block, current);
                var span = new ScopeSpan { Scope = child, Start = offset, End = text.Text.Length, IsCase = isCase };
                scopes.Add(span); spans.Push(span); current = child;
            }
            void Close(int offset)
            {
                if (spans.Count <= 1) return;
                spans.Pop().End = offset;
                current = current.Parent;
            }
            Symbol Declare(Token token, SymbolKind kind)
            {
                var symbol = new Symbol(token.Text, kind, text.Span(token.Start, token.End), current.Id);
                references[symbol] = new List<Range>();
                if (current.Declarations.ContainsKey(token.Text)) duplicates.Add(symbol);
                else current.Declarations.Add(token.Text, symbol);
                return symbol;
            }
            for (int i = 0; i < tokens.Count; i++)
            {
                Token t = tokens[i];
                string previous = i > 0 ? tokens[i - 1].Text : "";
                string next = i + 1 < tokens.Count ? tokens[i + 1].Text : "";
                if (t.Text == "case")
                {
                    if (spans.Peek().IsCase) Close(t.Start);
                    Open(t.Start, true); pattern = true; patternName = true;
                }
                else if (t.Text == "=" && next == ">") pattern = false;
                else if (t.Text == "{") Open(t.Start, false);
                else if (t.Text == "}")
                {
                    if (spans.Peek().IsCase) Close(t.Start);
                    Close(t.End);
                }
                else if (t.Identifier)
                {
                    Range range = text.Span(t.Start, t.End);
                    if (previous == "actor") Declare(t, SymbolKind.Actor);
                    else if (pattern)
                    {
                        if (patternName) patternName = false;
                        else Declare(t, SymbolKind.Parameter);
                    }
                    else if (previous == "let")
                    {
                        var symbol = Declare(t, SymbolKind.Variable);
                        int end = i + 1, parentheses = 0;
                        while (end < tokens.Count)
                        {
                            string part = tokens[end].Text;
                            if (parentheses == 0 && (part == ";" || part == "}" || part == "case")) break;
                            if (part == "(") parentheses++;
                            if (part == ")") parentheses--;
                            end++;
                        }
                        initializerEnds[symbol] = end < tokens.Count ? tokens[end].Start : text.Text.Length;
                    }
                    else if (next != "(")
                    {
                        Symbol symbol = Resolve(current, t.Text, t.Start);
                        if (symbol == null) undefined.Add((range, t.Text));
                        else { references[symbol].Add(range); current.Uses.Add(symbol); }
                    }
                }
            }
        }

        public bool WouldCapture(Symbol symbol, string name)
        {
            if (Declarations.Any(s => s != symbol && s.ScopeId == symbol.ScopeId && s.Name == name)) return true;
            bool Inside(Position p)
            {
                for (Scope scope = ScopeAt(p); scope != null; scope = scope.Parent)
                    if (scope.Id == symbol.ScopeId) return true;
                return false;
            }
            int start = text.OffsetOf(symbol.DeclarationRange.Start);
            foreach (var pair in references)
                if (pair.Key.Name == name)
                    foreach (var range in pair.Value)
                        if (text.OffsetOf(range.Start) >= start && Inside(range.Start)) return true;
            foreach (var item in undefined)
                if (item.name == name && text.OffsetOf(item.range.Start) >= start && Inside(item.range.Start)) return true;
            return false;
        }

        private Symbol Resolve(Scope scope, string name, int offset)
        {
            for (; scope != null; scope = scope.Parent)
                if (scope.Declarations.TryGetValue(name, out var symbol) &&
                    (!initializerEnds.TryGetValue(symbol, out int end) || offset >= end)) return symbol;
            return null;
        }
        private bool Contains(Range range, int offset) =>
            text.OffsetOf(range.Start) <= offset && offset < text.OffsetOf(range.End);

        public Symbol SymbolAt(Position p)
        {
            int offset = text.OffsetOf(p);
            foreach (var pair in references)
                if (Contains(pair.Key.DeclarationRange, offset) || pair.Value.Any(r => Contains(r, offset)))
                    return pair.Key;
            return null;
        }
        public Location[] References(Symbol sym)
        {
            if (sym == null || !references.TryGetValue(sym, out var uses)) return Array.Empty<Location>();
            return new[] { sym.DeclarationRange }.Concat(uses).Select(r => new Location("file:///document", r)).ToArray();
        }
        public Scope ScopeAt(Position p)
        {
            int offset = text.OffsetOf(p);
            return scopes.Last(s => s.Start <= offset && offset <= s.End).Scope;
        }
        public List<Symbol> VisibleSymbols(Position p)
        {
            int offset = text.OffsetOf(p);
            var result = new List<Symbol>();
            var names = new HashSet<string>();
            for (Scope scope = ScopeAt(p); scope != null; scope = scope.Parent)
                foreach (var sym in scope.Declarations.Values)
                    if (text.OffsetOf(sym.DeclarationRange.Start) <= offset &&
                        (!initializerEnds.TryGetValue(sym, out int end) || offset >= end ||
                         Contains(sym.DeclarationRange, offset)) && names.Add(sym.Name)) result.Add(sym);
            return result;
        }
    }
}