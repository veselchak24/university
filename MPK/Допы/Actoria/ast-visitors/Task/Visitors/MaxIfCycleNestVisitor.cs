using ProgramTree;
namespace SimpleLang.Visitors
{
    public class MaxIfCycleNestVisitor : AutoVisitor
    {
        public int MaxNest;
        private int depth;
        public override void VisitCallNode(CallNode n)
        {
            bool branch = n.Name == "if" || n.Name == "cycle";
            if (branch) { depth++; MaxNest = System.Math.Max(MaxNest, depth); }
            base.VisitCallNode(n);
            if (branch) depth--;
        }
    }
}