using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using ProgramTree;

namespace SimpleLang.Visitors
{
    public class GenCodeVisitor : Visitor
    {
        private readonly GenCodeCreator code = new GenCodeCreator();
        private readonly Stack<Dictionary<string, LocalBuilder>> scopes = new Stack<Dictionary<string, LocalBuilder>>();
        private Type valueType;
        public GenCodeVisitor() { scopes.Push(new Dictionary<string, LocalBuilder>()); }

        private LocalBuilder Find(string name)
        {
            foreach (var scope in scopes)
                if (scope.TryGetValue(name, out var local)) return local;
            throw new InvalidOperationException("Необъявленная переменная: " + name);
        }
        private void Require(Type type)
        {
            if (valueType != type) throw new InvalidOperationException("Ожидался тип " + type.Name);
        }
        public override void VisitIdNode(IdNode n)
        {
            var local = Find(n.Name);
            code.Emit(OpCodes.Ldloc, local);
            valueType = local.LocalType;
        }
        public override void VisitIntNumNode(IntNumNode n) { code.Emit(OpCodes.Ldc_I4, n.Num); valueType = typeof(int); }
        public override void VisitStringNode(StringNode n) { code.Emit(OpCodes.Ldstr, n.Value); valueType = typeof(string); }
        public override void VisitSelfNode(SelfNode n) { code.Emit(OpCodes.Ldstr, "self"); valueType = typeof(string); }
        public override void VisitBinOpNode(BinOpNode n)
        {
            if (n.Op == "and" || n.Op == "or")
            {
                var shortcut = code.DefineLabel();
                var finish = code.DefineLabel();
                n.Left.Visit(this); Require(typeof(bool));
                code.Emit(n.Op == "and" ? OpCodes.Brfalse : OpCodes.Brtrue, shortcut);
                n.Right.Visit(this); Require(typeof(bool));
                code.Emit(OpCodes.Br, finish);
                code.MarkLabel(shortcut);
                code.Emit(OpCodes.Ldc_I4, n.Op == "and" ? 0 : 1);
                code.MarkLabel(finish);
                valueType = typeof(bool);
                return;
            }
            n.Left.Visit(this); Require(typeof(int));
            n.Right.Visit(this); Require(typeof(int));
            switch (n.Op)
            {
                case "+": code.Emit(OpCodes.Add); break;
                case "-": code.Emit(OpCodes.Sub); break;
                case "*": code.Emit(OpCodes.Mul); break;
                case "/": code.Emit(OpCodes.Div); break;
                case "==": code.Emit(OpCodes.Ceq); valueType = typeof(bool); return;
                case "!=": code.Emit(OpCodes.Ceq); code.Emit(OpCodes.Ldc_I4, 0); code.Emit(OpCodes.Ceq); valueType = typeof(bool); return;
                case "<": code.Emit(OpCodes.Clt); valueType = typeof(bool); return;
                case ">": code.Emit(OpCodes.Cgt); valueType = typeof(bool); return;
                case "<=": code.Emit(OpCodes.Cgt); code.Emit(OpCodes.Ldc_I4, 0); code.Emit(OpCodes.Ceq); valueType = typeof(bool); return;
                case ">=": code.Emit(OpCodes.Clt); code.Emit(OpCodes.Ldc_I4, 0); code.Emit(OpCodes.Ceq); valueType = typeof(bool); return;
                default: throw new NotSupportedException("Оператор: " + n.Op);
            }
            valueType = typeof(int);
        }
        public override void VisitCallNode(CallNode n)
        {
            foreach (var arg in n.Args) { arg.Visit(this); Require(typeof(int)); }
            MethodInfo method = n.Name == "abs" && n.Args.Count == 1
                ? typeof(Math).GetMethod("Abs", new[] { typeof(int) })
                : n.Name == "min" && n.Args.Count == 2 ? typeof(Math).GetMethod("Min", new[] { typeof(int), typeof(int) })
                : n.Name == "max" && n.Args.Count == 2 ? typeof(Math).GetMethod("Max", new[] { typeof(int), typeof(int) }) : null;
            if (method == null) throw new NotSupportedException("Неизвестная функция: " + n.Name);
            code.Emit(OpCodes.Call, method); valueType = typeof(int);
        }
        public override void VisitSendNode(SendNode n) { n.Msg.Visit(this); code.EmitWriteLine(valueType); }
        public override void VisitLetNode(LetNode n)
        {
            n.Expr.Visit(this);
            var scope = scopes.Peek();
            if (scope.ContainsKey(n.Name)) throw new InvalidOperationException("Повторное объявление: " + n.Name);
            var local = code.DeclareLocal(valueType);
            scope.Add(n.Name, local); code.Emit(OpCodes.Stloc, local);
        }
        public override void VisitBlockNode(BlockNode n)
        {
            scopes.Push(new Dictionary<string, LocalBuilder>());
            foreach (var st in n.StList) st.Visit(this);
            scopes.Pop();
        }
        public override void VisitExprStatementNode(ExprStatementNode n) { n.Expr.Visit(this); code.Emit(OpCodes.Pop); }
        public override void VisitSpawnNode(SpawnNode n) => throw new NotSupportedException("spawn требует среды исполнения актёров");
        public override void VisitBecomeNode(BecomeNode n) => throw new NotSupportedException("become требует среды исполнения актёров");
        public override void VisitStopNode(StopNode n) => throw new NotSupportedException("stop требует среды исполнения актёров");
        public void EndProgram() => code.EndProgram();
        public void RunProgram() => code.RunProgram();
        public void PrintCommands() { foreach (var s in code.commands) Console.WriteLine(s); }
    }
}