using System.Collections.Generic;
using ProgramTree;

namespace SimpleLang.Visitors
{
    public class MessageFlowVisitor : AutoVisitor
    {
        public readonly List<(string target, string msg)> Flows = new List<(string, string)>();
        public readonly List<(string sender, string target, string msg)> Edges = new List<(string, string, string)>();
        private string sender = "?";

        public override void VisitActorNode(ActorNode n)
        {
            string previous = sender;
            sender = n.Name;
            base.VisitActorNode(n);
            sender = previous;
        }

        public override void VisitSendNode(SendNode n)
        {
            string target = Name(n.Target), msg = Name(n.Msg);
            Flows.Add((target, msg));
            Edges.Add((sender, target, msg));
            base.VisitSendNode(n);
        }

        private static string Name(ExprNode e) => e is IdNode id ? id.Name :
            e is CallNode call ? call.Name : e is SelfNode ? "self()" :
            e is IntNumNode num ? num.Num.ToString() : e is StringNode str ? str.Value : "?";
    }
}