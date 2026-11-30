namespace WorkflowPlatform.Learning.Tests;

public class SampleWorkflowTransition
{
    public SampleWorkflowTransition(string fromStep, string toStep)
    {
        FromStep = fromStep;
        ToStep = toStep;
    }

    public string FromStep { get; }
    public string ToStep { get; }
}

public class SampleWorkflowDefinition
{
    public List<SampleWorkflowTransition> Transitions { get; } = new();
}

public class SampleWorkflowInstance
{
    public SampleWorkflowInstance(SampleWorkflowDefinition definition, string currentStep)
    {
        Definition = definition;
        CurrentStep = currentStep;
    }

    public SampleWorkflowDefinition Definition { get; }
    public string CurrentStep { get; private set; }

    public IEnumerable<SampleWorkflowTransition> GetAvailableTransitions() =>
        Definition.Transitions.Where(t => t.FromStep == CurrentStep);

    public void MoveToNextStep(SampleWorkflowTransition transition, string actor)
    {
        CurrentStep = transition.ToStep;
    }
}

public class DeferredExecutionAndClosuresTests
{
    [Fact]
    public void Where_UsesUpdatedCapturedVariableAndMutatedSourceWhenEnumerated()
    {
        // Arrange
        var steps = new List<string> { "Reported", "Triaged", "Closed" };
        int minLength = 7;
        var query = steps.Where(s => s.Length > minLength);

        minLength = 6;
        steps.Add("Rejected");

        // Act
        var result = query.ToList();

        // Assert
        // Reason: expected values stay inline for readability; CA1861 guards hot-path
        // allocations, and a test allocates this array once per run.
#pragma warning disable CA1861 // Avoid constant arrays as arguments
        Assert.Equal(new[] { "Reported", "Triaged", "Rejected" }, result);
#pragma warning restore CA1861 // Avoid constant arrays as arguments
    }

    [Fact]
    public void Select_WithoutToList_ReEvaluatesSelectorOnEachEnumeration()
    {
        // Arrange
        var steps = new List<string> { "Reported", "Triaged", "Closed", "Rejected" };
        int calls = 0;
        var upper = steps.Select(s =>
        {
            calls++;
            return s.ToUpperInvariant();
        });

        // Act & Assert
        foreach (var _ in upper) { }
        Assert.Equal(4, calls);

        foreach (var _ in upper) { }
        Assert.Equal(8, calls);
    }

    [Fact]
    public void Select_WithToList_MaterializesOnceAndReusesCachedList()
    {
        // Arrange
        var steps = new List<string> { "Reported", "Triaged", "Closed", "Rejected" };
        int calls = 0;
        var upper = steps.Select(s =>
        {
            calls++;
            return s.ToUpperInvariant();
        }).ToList();

        // Act & Assert
        foreach (var _ in upper) { }
        Assert.Equal(4, calls);

        foreach (var _ in upper) { }
        Assert.Equal(4, calls);
    }

    [Fact]
    public void ClosuresInLoops_ForSharesLoopVariableWhileForeachCapturesPerIteration()
    {
        // Arrange
        var fromFor = new List<Func<int>>();
        for (int i = 0; i < 3; i++) fromFor.Add(() => i);

        var fromForeach = new List<Func<int>>();
        foreach (var x in new[] { 0, 1, 2 }) fromForeach.Add(() => x);

        // Act
        int[] fromForValues = fromFor.Select(f => f()).ToArray();
        int[] fromForeachValues = fromForeach.Select(f => f()).ToArray();

        // Assert
        // Reason: expected values stay inline for readability; CA1861 guards hot-path
        // allocations, and a test allocates this array once per run.
#pragma warning disable CA1861 // Avoid constant arrays as arguments
        Assert.Equal(new[] { 3, 3, 3 }, fromForValues);
        Assert.Equal(new[] { 0, 1, 2 }, fromForeachValues);
#pragma warning restore CA1861 // Avoid constant arrays as arguments
    }

    [Fact]
    public void Select_DefersParsingUntilSumEnumeratesSequence()
    {
        // Arrange
        var raw = new List<string> { "1", "2", "oops" };
        IEnumerable<int>? numbers = null;

        // Act
        Exception? lineAException = Record.Exception(() =>
        {
            numbers = raw.Select(int.Parse); // line A
        });

        int total = 0;
        Exception? lineBException = Record.Exception(() =>
        {
            total = numbers!.Sum(); // line B
        });

        // Assert
        Assert.Null(lineAException);
        Assert.IsType<FormatException>(lineBException);
        Assert.Equal(0, total);
    }

    [Fact]
    public void GetAvailableTransitions_ReadsUpdatedCurrentStepOnInstanceWhenEnumerated()
    {
        // Arrange
        var definition = new SampleWorkflowDefinition();
        var t1 = new SampleWorkflowTransition("Draft", "Review");
        var t2 = new SampleWorkflowTransition("Draft", "Archived");
        var t3 = new SampleWorkflowTransition("Review", "Approved");
        definition.Transitions.AddRange(new[] { t1, t2, t3 });

        var instance = new SampleWorkflowInstance(definition, "Draft");

        // Act
        var available = instance.GetAvailableTransitions();
        instance.MoveToNextStep(available.First(), "alice");
        var shownToUser = available.ToList();

        // Assert
        Assert.Equal("Review", instance.CurrentStep);
        Assert.Equal(new[] { t3 }, shownToUser);
    }
}
