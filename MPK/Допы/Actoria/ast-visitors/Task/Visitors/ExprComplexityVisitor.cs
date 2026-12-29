using System.Linq;
using System.Collections.Generic;
using ProgramTree;

namespace SimpleLang.Visitors
{
    public class ExprComplexityVisitor : AutoVisitor
    {
        private readonly List<int> values = new List<int>();
        private static int Complexity(ExprNode e) => e is BinOpNode b ? 1 + Complexity(b.Left) + Complexity(b.Right) :
            e is CallNode c ? 1 + c.Args.ConvertAll(Complexity).Sum() : 1;
        public override void VisitExprStatementNode(ExprStatementNode n) { values.Add(Complexity(n.Expr)); base.VisitExprStatementNode(n); }
        public override void VisitLetNode(LetNode n) { values.Add(Complexity(n.Expr)); base.VisitLetNode(n); }
        public override void VisitSendNode(SendNode n) { values.Add(Complexity(n.Msg)); base.VisitSendNode(n); }
        public List<int> getComplexityList() => new List<int>(values);
    }
}