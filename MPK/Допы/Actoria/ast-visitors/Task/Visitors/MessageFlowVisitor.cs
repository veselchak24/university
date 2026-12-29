using System.Collections.Generic;
using ProgramTree;

namespace SimpleLang.Visitors
{
    public class MessageFlowVisitor : AutoVisitor
    {
        public List<(string target, string msg)> Flows = new List<(string, string)>();

        public override void VisitSendNode(SendNode n)
        {
            string target = ExtractName(n.Target);
            string msg = ExtractName(n.Msg);
            Flows.Add((target, msg));
            base.VisitSendNode(n);
        }

        private string ExtractName(ExprNode e)
        {
            if (e is IdNode id) return id.Name;
            if (e is CallNode c) return c.Name;
            return "?";
        }
    }
}