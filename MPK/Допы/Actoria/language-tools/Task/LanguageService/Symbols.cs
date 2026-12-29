using System.Collections.Generic;
using LanguageService;

namespace LanguageService
{
    public enum SymbolKind { Variable, Function, Parameter, Block, Actor }

    public enum ScopeKind { Program, Block, CycleBody, IfBranch }

    public class Symbol
    {
        public string Name;
        public SymbolKind Kind;
        public Range DeclarationRange;
        public int ScopeId;

        public Symbol(string name, SymbolKind kind, Range declarationRange, int scopeId)
        {
            Name = name;
            Kind = kind;
            DeclarationRange = declarationRange;
            ScopeId = scopeId;
        }
    }

    public class Scope
    {
        public int Id;
        public ScopeKind Kind;
        public Scope Parent;
        public Dictionary<string, Symbol> Declarations = new Dictionary<string, Symbol>();
        public List<Symbol> Uses = new List<Symbol>();

        public Scope(int id, ScopeKind kind, Scope parent)
        {
            Id = id;
            Kind = kind;
            Parent = parent;
        }
    }
}