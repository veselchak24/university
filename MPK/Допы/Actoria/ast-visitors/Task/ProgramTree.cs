using System.Collections.Generic;
using SimpleLang.Visitors;

namespace ProgramTree
{
    public abstract class Node
    {
        public abstract void Visit(Visitor v);
    }

    public abstract class ExprNode : Node { }

    public class IdNode : ExprNode
    {
        public string Name { get; set; }
        public IdNode(string name) { Name = name; }
        public override void Visit(Visitor v) { v.VisitIdNode(this); }
    }

    public class IntNumNode : ExprNode
    {
        public int Num { get; set; }
        public IntNumNode(int num) { Num = num; }
        public override void Visit(Visitor v) { v.VisitIntNumNode(this); }
    }

    public class StringNode : ExprNode
    {
        public string Value { get; set; }
        public StringNode(string value) { Value = value; }
        public override void Visit(Visitor v) { v.VisitStringNode(this); }
    }

    public class SelfNode : ExprNode
    {
        public override void Visit(Visitor v) { v.VisitSelfNode(this); }
    }

    public class BinOpNode : ExprNode
    {
        public ExprNode Left { get; set; }
        public ExprNode Right { get; set; }
        public string Op { get; set; }
        public BinOpNode(ExprNode left, ExprNode right, string op) { Left = left; Right = right; Op = op; }
        public override void Visit(Visitor v) { v.VisitBinOpNode(this); }
    }

    public class CallNode : ExprNode
    {
        public string Name { get; set; }
        public List<ExprNode> Args = new List<ExprNode>();
        public CallNode(string name, List<ExprNode> args) { Name = name; Args = args; }
        public override void Visit(Visitor v) { v.VisitCallNode(this); }
    }

    public abstract class StatementNode : Node { }

    public class BlockNode : StatementNode
    {
        public List<StatementNode> StList = new List<StatementNode>();
        public BlockNode(StatementNode stat) { Add(stat); }
        public void Add(StatementNode stat) { StList.Add(stat); }
        public override void Visit(Visitor v) { v.VisitBlockNode(this); }
    }

    public class SendNode : StatementNode
    {
        public ExprNode Target { get; set; }
        public ExprNode Msg { get; set; }
        public SendNode(ExprNode target, ExprNode msg) { Target = target; Msg = msg; }
        public override void Visit(Visitor v) { v.VisitSendNode(this); }
    }

    public class SpawnNode : StatementNode
    {
        public ExprNode ActorRef { get; set; }
        public SpawnNode(ExprNode actorRef) { ActorRef = actorRef; }
        public override void Visit(Visitor v) { v.VisitSpawnNode(this); }
    }

    public class BecomeNode : StatementNode
    {
        public ExprNode NewBehaviour { get; set; }
        public BecomeNode(ExprNode nb) { NewBehaviour = nb; }
        public override void Visit(Visitor v) { v.VisitBecomeNode(this); }
    }

    public class StopNode : StatementNode
    {
        public ExprNode Reason { get; set; }
        public StopNode(ExprNode reason) { Reason = reason; }
        public override void Visit(Visitor v) { v.VisitStopNode(this); }
    }

    public class LetNode : StatementNode
    {
        public string Name { get; set; }
        public ExprNode Expr { get; set; }
        public LetNode(string name, ExprNode expr) { Name = name; Expr = expr; }
        public override void Visit(Visitor v) { v.VisitLetNode(this); }
    }

    public class EmptyNode : StatementNode
    {
        public override void Visit(Visitor v) { v.VisitEmptyNode(this); }
    }

    public class ExprStatementNode : StatementNode
    {
        public ExprNode Expr { get; set; }
        public ExprStatementNode(ExprNode expr) { Expr = expr; }
        public override void Visit(Visitor v) { v.VisitExprStatementNode(this); }
    }
    public class ActorNode : StatementNode
    {
        public string Name { get; set; }
        public List<CaseNode> Cases { get; set; }
        public ActorNode(string name, List<CaseNode> cases) { Name = name; Cases = cases; }
        public override void Visit(Visitor v) { v.VisitActorNode(this); }
    }

    public class CaseNode : StatementNode
    {
        public string Pattern { get; set; }
        public BlockNode Body { get; set; }
        public CaseNode(string pattern, List<StatementNode> statements)
        {
            Pattern = pattern;
            Body = new BlockNode(new EmptyNode());
            Body.StList = statements;
        }
        public override void Visit(Visitor v) { v.VisitCaseNode(this); }
    }
}