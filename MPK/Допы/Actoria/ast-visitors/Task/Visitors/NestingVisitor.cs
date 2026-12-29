using ProgramTree;

namespace SimpleLang.Visitors
{
    public class NestingVisitor : AutoVisitor
    {
        private int currentDepth = 0;
        public int MaxDepth { get; private set; } = 0;

        public override void VisitBlockNode(BlockNode bl)
        {
            currentDepth++;
            if (currentDepth > MaxDepth) MaxDepth = currentDepth;
            base.VisitBlockNode(bl);
            currentDepth--;
        }
    }
}