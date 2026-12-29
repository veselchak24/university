using ProgramTree;

namespace SimpleLang.Visitors
{
    public class ActorCountVisitor : AutoVisitor
    {
        public int ActorCount { get; private set; }
        public override void VisitActorNode(ActorNode n)
        {
            ActorCount++;
            base.VisitActorNode(n);
        }
    }
}