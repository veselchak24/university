using System.Collections.Generic;
using System.Linq;
using ProgramTree;

namespace SimpleLang.Visitors
{
    public class CommonlyUsedVarVisitor : AutoVisitor
    {
        private readonly Dictionary<string, int> counts = new Dictionary<string, int>();
        public override void VisitIdNode(IdNode n)
        {
            counts[n.Name] = counts.TryGetValue(n.Name, out int count) ? count + 1 : 1;
        }
        public string mostCommonlyUsedVar() => counts.OrderByDescending(p => p.Value)
            .ThenBy(p => p.Key, System.StringComparer.Ordinal).Select(p => p.Key).FirstOrDefault();
    }
}