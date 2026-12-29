using ProgramTree;

namespace SimpleLang.Visitors
{
    public class CountCyclesOpVisitor : AutoVisitor
    {
        private int count;
        public override void VisitCallNode(CallNode n)
        {
            if (n.Name == "cycle") count++;
            base.VisitCallNode(n);
        }
        public int MidCount() => count;
    }
}