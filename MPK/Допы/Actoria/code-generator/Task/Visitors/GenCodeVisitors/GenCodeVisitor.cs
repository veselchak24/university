using System;
using System.Collections.Generic;
using ProgramTree;
using System.Reflection.Emit;

namespace SimpleLang.Visitors
{
    public class GenCodeVisitor : Visitor
    {
        private Dictionary<string, LocalBuilder> vars = new Dictionary<string, LocalBuilder>();
        private GenCodeCreator genc;

        public GenCodeVisitor()
        {
            genc = new GenCodeCreator();
        }

        public override void VisitIdNode(IdNode id)
        {
            genc.Emit(OpCodes.Ldloc, vars[id.Name]);
        }

        public override void VisitIntNumNode(IntNumNode num)
        {
            genc.Emit(OpCodes.Ldc_I4, num.Num);
        }

        public override void VisitStringNode(StringNode n)
        {
            foreach (char c in n.Value)
            {
                genc.Emit(OpCodes.Ldc_I4, (int)c);
            }
        }

        public override void VisitBinOpNode(BinOpNode binop)
        {
            binop.Left.Visit(this);
            binop.Right.Visit(this);
            switch (binop.Op)
            {
                case "+": genc.Emit(OpCodes.Add); break;
                case "-": genc.Emit(OpCodes.Sub); break;
                case "*": genc.Emit(OpCodes.Mul); break;
                case "/": genc.Emit(OpCodes.Div); break;
            }
        }

        public override void VisitCallNode(CallNode n)
        {
            foreach (var arg in n.Args)
                arg.Visit(this);
        }

        public override void VisitSendNode(SendNode n)
        {
            n.Msg.Visit(this);
            genc.EmitWriteLine();
        }

        public override void VisitSpawnNode(SpawnNode n) { }

        public override void VisitBecomeNode(BecomeNode n) { }

        public override void VisitStopNode(StopNode n) { }

        public override void VisitLetNode(LetNode n)
        {
            n.Expr.Visit(this);
            if (!vars.ContainsKey(n.Name))
                vars[n.Name] = genc.DeclareLocal(typeof(int));
            genc.Emit(OpCodes.Stloc, vars[n.Name]);
        }

        public override void VisitBlockNode(BlockNode bl)
        {
            foreach (var st in bl.StList)
                st.Visit(this);
        }

        public override void VisitExprStatementNode(ExprStatementNode n)
        {
            n.Expr.Visit(this);
        }

        public override void VisitEmptyNode(EmptyNode n) { }
        public override void VisitSelfNode(SelfNode n) { }

        public void EndProgram()
        {
            genc.EndProgram();
        }

        public void RunProgram()
        {
            genc.RunProgram();
        }

        public void PrintCommands()
        {
            foreach (var s in genc.commands)
                Console.WriteLine(s);
        }
    }
}