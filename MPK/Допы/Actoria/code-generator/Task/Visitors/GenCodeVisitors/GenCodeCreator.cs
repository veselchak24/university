using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;

namespace SimpleLang.Visitors
{
    internal sealed class GenCodeCreator
    {
        private readonly DynamicMethod method = new DynamicMethod("Actoria", typeof(void), Type.EmptyTypes);
        private readonly ILGenerator gen;
        private bool trace = true, ended;
        public readonly List<string> commands = new List<string>();
        public GenCodeCreator() { gen = method.GetILGenerator(); }
        private void Log(string value) { if (trace) commands.Add(value); }
        public void Emit(OpCode op) { gen.Emit(op); Log(op.ToString()); }
        public void Emit(OpCode op, int value) { gen.Emit(op, value); Log(op + " " + value); }
        public void Emit(OpCode op, string value) { gen.Emit(op, value); Log(op + " " + value); }
        public void Emit(OpCode op, LocalBuilder local) { gen.Emit(op, local); Log(op + " var" + local.LocalIndex); }
        public void Emit(OpCode op, MethodInfo info) { gen.Emit(op, info); Log(op + " " + info.Name); }
        public void Emit(OpCode op, Label label) { gen.Emit(op, label); Log(op + " " + label.GetHashCode()); }
        public LocalBuilder DeclareLocal(Type type)
        {
            var local = gen.DeclareLocal(type);
            Log("DeclareLocal var" + local.LocalIndex + ": " + type);
            return local;
        }
        public Label DefineLabel() => gen.DefineLabel();
        public void MarkLabel(Label label) { gen.MarkLabel(label); Log("MarkLabel " + label.GetHashCode()); }
        public void EmitWriteLine(Type type)
        {
            var write = typeof(Console).GetMethod("WriteLine", new[] { type });
            if (write == null) throw new NotSupportedException("Нет вывода для " + type);
            gen.Emit(OpCodes.Call, write); Log("WriteLine " + type.Name);
        }
        public void EmitWriteLine() => EmitWriteLine(typeof(int));
        public void EmitWriteLineString() => EmitWriteLine(typeof(string));
        public void EndProgram()
        {
            if (!ended) { Emit(OpCodes.Ret); ended = true; }
        }
        public void RunProgram()
        {
            EndProgram();
            ((Action)method.CreateDelegate(typeof(Action)))();
        }
        public void WriteCommandsOn() { trace = true; }
        public void WriteCommandsOff() { trace = false; }
    }
}