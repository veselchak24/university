using System;
using System.Collections.Generic;
using ProgramTree;

namespace SimpleLang.Visitors
{
    public abstract class Visitor
    {
        public virtual void VisitActorNode(ActorNode n) { }
        public virtual void VisitCaseNode(CaseNode n) { }
        public virtual void VisitIdNode(IdNode id) { }
        public virtual void VisitIntNumNode(IntNumNode num) { }
        public virtual void VisitBinOpNode(BinOpNode binop) { }
        public virtual void VisitBlockNode(BlockNode bl) { }
        public virtual void VisitSendNode(SendNode n) { }
        public virtual void VisitSpawnNode(SpawnNode n) { }
        public virtual void VisitBecomeNode(BecomeNode n) { }
        public virtual void VisitStopNode(StopNode n) { }
        public virtual void VisitLetNode(LetNode n) { }
        public virtual void VisitCallNode(CallNode n) { }
        public virtual void VisitSelfNode(SelfNode n) { }
        public virtual void VisitStringNode(StringNode n) { }
        public virtual void VisitEmptyNode(EmptyNode n) { }
        public virtual void VisitExprStatementNode(ExprStatementNode n) { }
    }
}