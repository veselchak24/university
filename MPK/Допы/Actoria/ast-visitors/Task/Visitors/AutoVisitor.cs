using System.Collections.Generic;
using ProgramTree;

namespace SimpleLang.Visitors
{
    public class AutoVisitor : Visitor
    {
        public override void VisitActorNode(ActorNode n) { foreach (var c in n.Cases) c.Visit(this); }
        public override void VisitCaseNode(CaseNode n) { n.Body.Visit(this); }
        public override void VisitIdNode(IdNode id) { }
        public override void VisitIntNumNode(IntNumNode num) { }
        public override void VisitStringNode(StringNode n) { }
        public override void VisitSelfNode(SelfNode n) { }
        public override void VisitBinOpNode(BinOpNode binop)
        {
            binop.Left.Visit(this);
            binop.Right.Visit(this);
        }
        public override void VisitCallNode(CallNode n)
        {
            foreach (var arg in n.Args) arg.Visit(this);
        }
        public override void VisitBlockNode(BlockNode bl)
        {
            foreach (var st in bl.StList) st.Visit(this);
        }
        public override void VisitSendNode(SendNode n)
        {
            n.Target.Visit(this);
            n.Msg.Visit(this);
        }
        public override void VisitSpawnNode(SpawnNode n)
        {
            n.ActorRef.Visit(this);
        }
        public override void VisitBecomeNode(BecomeNode n)
        {
            n.NewBehaviour.Visit(this);
        }
        public override void VisitStopNode(StopNode n)
        {
            n.Reason.Visit(this);
        }
        public override void VisitLetNode(LetNode n)
        {
            n.Expr.Visit(this);
        }
        public override void VisitEmptyNode(EmptyNode n) { }
        public override void VisitExprStatementNode(ExprStatementNode n)
        {
            n.Expr.Visit(this);
        }
    }
}