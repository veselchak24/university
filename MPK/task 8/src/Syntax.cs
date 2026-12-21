namespace MpkTask8;

public abstract record Expression;
public sealed record IntegerExpression(int Value) : Expression;
public sealed record VariableExpression(string Name) : Expression;
public sealed record UnaryExpression(char Operation, Expression Operand) : Expression;
public sealed record BinaryExpression(string Operation, Expression Left, Expression Right) : Expression;

public abstract record Statement;
public sealed record BlockStatement(IReadOnlyList<Statement> Statements) : Statement;
public sealed record VariableDeclarationStatement(IReadOnlyList<string> Names) : Statement;
public sealed record AssignmentStatement(string Name, Expression Value) : Statement;
public sealed record WriteStatement(Expression Value) : Statement;
public sealed record CycleStatement(Expression Count, Statement Body) : Statement;
public sealed record IfStatement(Expression Condition, Statement ThenBranch, Statement? ElseBranch) : Statement;
public sealed record WhileStatement(Expression Condition, Statement Body) : Statement;
public sealed record RepeatStatement(IReadOnlyList<Statement> Statements, Expression Condition) : Statement;
