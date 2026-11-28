namespace WorkflowPlatform.Core;

public sealed class InvalidStartStepException : BusinessRuleException
{
    public InvalidStartStepException(string message) : base(message)
    {
    }
}
