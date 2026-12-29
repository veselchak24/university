using System.Text;
using ProgramTree;

namespace SimpleLang.Visitors
{
    public class PrettyPrintVisitor : Visitor
    {
        public StringBuilder Text = new StringBuilder();
        private int indent = 0;

        private void Indent() { Text.Append(new string(' ', indent * 2)); }
        private void Print(string s) { Text.Append(s); }
        private void PrintLine(string s) { Indent(); Text.AppendLine(s); }
        private void PrintStatements(System.Collections.Generic.List<StatementNode> statements)
        {
            for (int i = 0; i < statements.Count; i++)
            {
                statements[i].Visit(this);
                if (i + 1 < statements.Count && Text.Length >= System.Environment.NewLine.Length)
                    Text.Insert(Text.Length - System.Environment.NewLine.Length, ";");
            }
        }

        public override void VisitActorNode(ActorNode n)
        {
            PrintLine("actor " + n.Name + " {");
            indent++;
            PrintLine("receive {");
            indent++;
            foreach (var c in n.Cases) c.Visit(this);
            indent--;
            PrintLine("}");
            indent--;
            PrintLine("}");
        }
        public override void VisitCaseNode(CaseNode n)
        {
            PrintLine("case " + n.Pattern + " =>");
            indent++;
            PrintStatements(n.Body.StList);
            indent--;
        }
        public override void VisitIdNode(IdNode id) { Print(id.Name); }
        public override void VisitIntNumNode(IntNumNode num) { Print(num.Num.ToString()); }
        public override void VisitStringNode(StringNode n) { Print("\"" + n.Value + "\""); }
        public override void VisitSelfNode(SelfNode n) { Print("self()"); }

        public override void VisitBinOpNode(BinOpNode binop)
        {
            Print("(");
            binop.Left.Visit(this);
            Print(" " + binop.Op + " ");
            binop.Right.Visit(this);
            Print(")");
        }

        public override void VisitCallNode(CallNode n)
        {
            Print(n.Name + "(");
            for (int i = 0; i < n.Args.Count; i++)
            {
                if (i > 0) Print(", ");
                n.Args[i].Visit(this);
            }
            Print(")");
        }

        public override void VisitBlockNode(BlockNode bl)
        {
            PrintLine("{");
            indent++;
            PrintStatements(bl.StList);
            indent--;
            PrintLine("}");
        }

        public override void VisitSendNode(SendNode n)
        {
            Indent();
            Print("send(");
            n.Target.Visit(this);
            Print(", ");
            n.Msg.Visit(this);
            PrintLine(")");
        }

        public override void VisitSpawnNode(SpawnNode n)
        {
            Indent();
            Print("spawn(");
            n.ActorRef.Visit(this);
            PrintLine(")");
        }

        public override void VisitBecomeNode(BecomeNode n)
        {
            Indent();
            Print("become(");
            n.NewBehaviour.Visit(this);
            PrintLine(")");
        }

        public override void VisitStopNode(StopNode n)
        {
            Indent();
            Print("stop(");
            n.Reason.Visit(this);
            PrintLine(")");
        }

        public override void VisitLetNode(LetNode n)
        {
            Indent();
            Print("let " + n.Name + " = ");
            n.Expr.Visit(this);
            PrintLine("");
        }

        public override void VisitEmptyNode(EmptyNode n) { }

        public override void VisitExprStatementNode(ExprStatementNode n)
        {
            Indent();
            n.Expr.Visit(this);
            PrintLine("");
        }
    }
}