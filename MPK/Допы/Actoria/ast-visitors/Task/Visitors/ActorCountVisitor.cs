using ProgramTree;

namespace SimpleLang.Visitors
{
    public class ActorCountVisitor : AutoVisitor
    {
        public int ActorCount { get; private set; } = 0;
        public override void VisitCallNode(CallNode n)
        {
            if (n.Name == "actor" || n.Name == "spawn") ActorCount++;
            base.VisitCallNode(n);
        }
    }
}