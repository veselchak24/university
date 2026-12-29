using ProgramTree;
namespace SimpleLang.Visitors
{
    public class AssignCountVisitor : AutoVisitor
    {
        public int Count;
        public override void VisitLetNode(LetNode n) { Count++; base.VisitLetNode(n); }
    }
}