using System.Collections.Generic;

namespace ProgramTree
{
    public class Node { }

    public class ExprNode : Node { }

    public class IdNode : ExprNode
    {
        public string Name { get; set; }
        public IdNode(string name) { Name = name; }
    }

    public class IntNumNode : ExprNode
    {
        public int Num { get; set; }
        public IntNumNode(int num) { Num = num; }
    }

    public class StatementNode : Node { }

    public class BlockNode : StatementNode
    {
        public List<StatementNode> StList = new List<StatementNode>();
        public BlockNode(StatementNode stat) { Add(stat); }
        public void Add(StatementNode stat) { StList.Add(stat); }
    }

    public class SendNode : StatementNode
    {
        public ExprNode Target { get; set; }
        public ExprNode Msg { get; set; }
        public SendNode(ExprNode target, ExprNode msg) { Target = target; Msg = msg; }
    }

    public class SpawnNode : StatementNode
    {
        public ExprNode ActorRef { get; set; }
        public SpawnNode(ExprNode actorRef) { ActorRef = actorRef; }
    }

    public class BecomeNode : StatementNode
    {
        public ExprNode NewBehaviour { get; set; }
        public BecomeNode(ExprNode nb) { NewBehaviour = nb; }
    }

    public class StopNode : StatementNode
    {
        public ExprNode Reason { get; set; }
        public StopNode(ExprNode reason) { Reason = reason; }
    }

    public class LetNode : StatementNode
    {
        public string Name { get; set; }
        public ExprNode Expr { get; set; }
        public LetNode(string name, ExprNode expr) { Name = name; Expr = expr; }
    }

    public class EmptyNode : StatementNode { }

    public class CallNode : ExprNode
    {
        public string Name { get; set; }
        public List<ExprNode> Args = new List<ExprNode>();
        public CallNode(string name, List<ExprNode> args) { Name = name; Args = args; }
    }

    public class BinOpNode : ExprNode
    {
        public ExprNode Left { get; set; }
        public ExprNode Right { get; set; }
        public string Op { get; set; }
        public BinOpNode(ExprNode left, ExprNode right, string op) { Left = left; Right = right; Op = op; }
    }

    public class StringNode : ExprNode
    {
        public string Value { get; set; }
        public StringNode(string value) { Value = value; }
    }

    public class SelfNode : ExprNode { }

    public class ExprStatementNode : StatementNode
    {
        public ExprNode Expr { get; set; }
        public ExprStatementNode(ExprNode expr) { Expr = expr; }
    }
    public class ActorNode : StatementNode
    {
        public string Name { get; set; }
        public List<CaseNode> Cases { get; set; }
        public ActorNode(string name, List<CaseNode> cases) { Name = name; Cases = cases; }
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
    }
}