using System;

public sealed class LexException : Exception
{
    public LexException(string message) : base(message) { }
}

public sealed class SyntaxException : Exception
{
    public SyntaxException(string message) : base(message) { }
}
