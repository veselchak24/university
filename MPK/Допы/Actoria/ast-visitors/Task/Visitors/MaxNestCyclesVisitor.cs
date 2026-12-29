using ProgramTree;
namespace SimpleLang.Visitors
{
    public class MaxNestCyclesVisitor : AutoVisitor
    {
        public int MaxNest;
        private int depth;
        public override void VisitCallNode(CallNode n)
        {
            bool cycle = n.Name == "cycle";
            if (cycle) { depth++; MaxNest = System.Math.Max(MaxNest, depth); }
            base.VisitCallNode(n);
            if (cycle) depth--;
        }
    }
}