namespace WorkflowPlatform.Core;

public sealed class InvalidTransitionException : BusinessRuleException
{
    public InvalidTransitionException(string message) : base(message)
    {
    }
}
