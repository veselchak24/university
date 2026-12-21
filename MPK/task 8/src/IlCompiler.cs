using System.Reflection;
using System.Reflection.Emit;

namespace MpkTask8;

public sealed class IlCompiler
{
    private static readonly MethodInfo WriteLine = typeof(Console).GetMethod(nameof(Console.WriteLine), new[] { typeof(int) })!;
    private readonly DynamicMethod method;
    private readonly ILGenerator generator;
    private readonly Dictionary<string, LocalBuilder> variables = new(StringComparer.Ordinal);
    private readonly List<string> instructions = new();

    public IlCompiler(Statement program)
    {
        method = new DynamicMethod("GeneratedProgram", typeof(void), Type.EmptyTypes, typeof(IlCompiler).Module, true);
        generator = method.GetILGenerator();
        DeclareVariables(program);
        EmitStatement(program);
        Emit(OpCodes.Ret);
    }

    public IReadOnlyList<string> Instructions => instructions;

    public void Run() => method.Invoke(null, null);

    private void DeclareVariables(Statement statement)
    {
        switch (statement)
        {
            case VariableDeclarationStatement declaration:
                foreach (var name in declaration.Names)
                {
                    if (variables.ContainsKey(name)) throw new InvalidOperationException($"переменная '{name}' объявлена повторно");
                    var local = generator.DeclareLocal(typeof(int));
                    variables.Add(name, local);
                    instructions.Add($".local int32 {name} (V_{local.LocalIndex})");
                }
                break;
            case BlockStatement block:
                foreach (var child in block.Statements) DeclareVariables(child);
                break;
            case CycleStatement cycle:
                DeclareVariables(cycle.Body);
                break;
            case IfStatement conditional:
                DeclareVariables(conditional.ThenBranch);
                if (conditional.ElseBranch is not null) DeclareVariables(conditional.ElseBranch);
                break;
            case WhileStatement loop:
                DeclareVariables(loop.Body);
                break;
            case RepeatStatement repeat:
                foreach (var child in repeat.Statements) DeclareVariables(child);
                break;
        }
    }

    private void EmitStatement(Statement statement)
    {
        switch (statement)
        {
            case BlockStatement block:
                foreach (var child in block.Statements) EmitStatement(child);
                break;
            case VariableDeclarationStatement:
                break;
            case AssignmentStatement assignment:
                EmitExpression(assignment.Value);
                Emit(OpCodes.Stloc, GetVariable(assignment.Name));
                break;
            case WriteStatement write:
                EmitExpression(write.Value);
                generator.Emit(OpCodes.Call, WriteLine);
                instructions.Add("call Console.WriteLine(int)");
                break;
            case CycleStatement cycle:
                EmitCycle(cycle);
                break;
            case IfStatement conditional:
                EmitIf(conditional);
                break;
            case WhileStatement loop:
                EmitWhile(loop);
                break;
            case RepeatStatement repeat:
                EmitRepeat(repeat);
                break;
            default:
                throw new InvalidOperationException($"неподдерживаемый оператор {statement.GetType().Name}");
        }
    }

    private void EmitCycle(CycleStatement cycle)
    {
        var remaining = generator.DeclareLocal(typeof(int));
        EmitExpression(cycle.Count);
        Emit(OpCodes.Stloc, remaining);
        var start = generator.DefineLabel();
        var end = generator.DefineLabel();
        Mark(start);
        Emit(OpCodes.Ldloc, remaining);
        Emit(OpCodes.Ldc_I4_0);
        EmitBranch(OpCodes.Ble, end);
        EmitStatement(cycle.Body);
        Emit(OpCodes.Ldloc, remaining);
        Emit(OpCodes.Ldc_I4_1);
        Emit(OpCodes.Sub);
        Emit(OpCodes.Stloc, remaining);
        EmitBranch(OpCodes.Br, start);
        Mark(end);
    }

    private void EmitIf(IfStatement conditional)
    {
        var elseLabel = generator.DefineLabel();
        var endLabel = generator.DefineLabel();
        EmitExpression(conditional.Condition);
        EmitBranch(OpCodes.Brfalse, elseLabel);
        EmitStatement(conditional.ThenBranch);
        if (conditional.ElseBranch is null)
        {
            Mark(elseLabel);
            return;
        }
        EmitBranch(OpCodes.Br, endLabel);
        Mark(elseLabel);
        EmitStatement(conditional.ElseBranch);
        Mark(endLabel);
    }

    private void EmitWhile(WhileStatement loop)
    {
        var start = generator.DefineLabel();
        var end = generator.DefineLabel();
        Mark(start);
        EmitExpression(loop.Condition);
        EmitBranch(OpCodes.Brfalse, end);
        EmitStatement(loop.Body);
        EmitBranch(OpCodes.Br, start);
        Mark(end);
    }

    private void EmitRepeat(RepeatStatement repeat)
    {
        var start = generator.DefineLabel();
        Mark(start);
        foreach (var statement in repeat.Statements) EmitStatement(statement);
        EmitExpression(repeat.Condition);
        EmitBranch(OpCodes.Brfalse, start);
    }

    private void EmitExpression(Expression expression)
    {
        switch (expression)
        {
            case IntegerExpression integer:
                generator.Emit(OpCodes.Ldc_I4, integer.Value);
                instructions.Add($"ldc.i4 {integer.Value}");
                break;
            case VariableExpression variable:
                Emit(OpCodes.Ldloc, GetVariable(variable.Name));
                break;
            case UnaryExpression unary:
                EmitExpression(unary.Operand);
                if (unary.Operation == '-')
                {
                    Emit(OpCodes.Neg);
                }
                break;
            case BinaryExpression binary:
                EmitExpression(binary.Left);
                EmitExpression(binary.Right);
                EmitBinaryOperation(binary.Operation);
                break;
            default:
                throw new InvalidOperationException($"неподдерживаемое выражение {expression.GetType().Name}");
        }
    }

    private void EmitBinaryOperation(string operation)
    {
        var opcode = operation switch
        {
            "+" => OpCodes.Add,
            "-" => OpCodes.Sub,
            "*" => OpCodes.Mul,
            "/" or "div" => OpCodes.Div,
            "mod" => OpCodes.Rem,
            _ => throw new InvalidOperationException($"неподдерживаемая операция '{operation}'")
        };
        Emit(opcode);
    }

    private LocalBuilder GetVariable(string name) => variables.TryGetValue(name, out var variable)
        ? variable
        : throw new InvalidOperationException($"переменная '{name}' не объявлена");

    private void Emit(OpCode opcode)
    {
        generator.Emit(opcode);
        instructions.Add(opcode.Name ?? opcode.ToString() ?? "unknown-opcode");
    }

    private void Emit(OpCode opcode, LocalBuilder variable)
    {
        generator.Emit(opcode, variable);
        instructions.Add($"{opcode.Name ?? opcode.ToString()} V_{variable.LocalIndex}");
    }

    private void EmitBranch(OpCode opcode, Label target)
    {
        generator.Emit(opcode, target);
        instructions.Add($"{opcode.Name} L_{target.GetHashCode()}");
    }

    private void Mark(Label label)
    {
        generator.MarkLabel(label);
        instructions.Add($"L_{label.GetHashCode()}:");
    }
}
