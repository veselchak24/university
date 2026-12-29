using System;
using System.Collections.Generic;
using ProgramTree;
using SimpleLang.Visitors;
using LanguageService;

namespace LanguageService
{
    public class DiagnosticsProvider
    {
        private readonly BlockNode root;
        private readonly SourceText text;

        public DiagnosticsProvider(BlockNode root, SourceText text)
        {
            this.root = root;
            this.text = text;
        }

        public Diagnostic[] GetAllDiagnostics()
        {
            throw new NotImplementedException();
        }
    }
}