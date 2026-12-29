using System.Collections.Generic;
using ProgramTree;

namespace SimpleLang.Visitors
{
    public class SendCountVisitor : AutoVisitor
    {
        public int Count { get; private set; } = 0;
        public override void VisitSendNode(SendNode n) { Count++; base.VisitSendNode(n); }
    }
}