using System.Collections.Generic;
using ProgramTree;

namespace SimpleLang.Visitors
{
    public class CallCountVisitor : AutoVisitor
    {
        public Dictionary<string, int> Counts = new Dictionary<string, int>();

        public override void VisitCallNode(CallNode n)
        {
            if (Counts.ContainsKey(n.Name)) Counts[n.Name]++;
            else Counts[n.Name] = 1;
            base.VisitCallNode(n);
        }
    }
}