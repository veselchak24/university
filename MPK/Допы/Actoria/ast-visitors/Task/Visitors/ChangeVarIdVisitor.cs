using ProgramTree;
namespace SimpleLang.Visitors
{
    public class ChangeVarIdVisitor : AutoVisitor
    {
        private readonly string from, to;
        public ChangeVarIdVisitor(string from, string to) { this.from = from; this.to = to; }
        public override void VisitIdNode(IdNode n) { if (n.Name == from) n.Name = to; }
        public override void VisitLetNode(LetNode n) { if (n.Name == from) n.Name = to; base.VisitLetNode(n); }
    }
}