using System;
using System.Collections.Generic;
using ProgramTree;
using SimpleLang.Visitors;
using LanguageService;

namespace LanguageService
{
    public class SemanticModel
    {
        private readonly BlockNode root;
        private readonly SourceText text;

        public SemanticModel(BlockNode root, SourceText text)
        {
            this.root = root;
            this.text = text;
        }

        public Symbol SymbolAt(Position p)
        {
            throw new NotImplementedException();
        }

        public Location[] References(Symbol sym)
        {
            throw new NotImplementedException();
        }

        public Scope ScopeAt(Position p)
        {
            throw new NotImplementedException();
        }

        public List<Symbol> VisibleSymbols(Position p)
        {
            throw new NotImplementedException();
        }
    }
}