namespace WorkflowPlatform.Core;

public sealed class TerminalTransitionException : BusinessRuleException
{
    public TerminalTransitionException(string message) : base(message)
    {
    }
}
