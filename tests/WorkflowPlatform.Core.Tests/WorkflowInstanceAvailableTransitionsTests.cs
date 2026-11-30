using WorkflowPlatform.Core;
namespace WorkflowPlatform.Core.Tests;

public class WorkflowInstanceAvailableTransitionsTests
{
    [Fact]
    public void GetAvailableTransitions_DefinitionHasTransitionsFromOtherSteps_ReturnsOnlyCurrentStepTransitions()
    {
        // Arrange
        var startStep = new WorkflowStep("Draft", StepKind.Start);
        var reviewStep = new WorkflowStep("Review", StepKind.Approval);
        var archiveStep = new WorkflowStep("Archive", StepKind.End);

        var draftToReview = new Transition("SubmitForReview", startStep, reviewStep);
        var draftToArchive = new Transition("DiscardDraft", startStep, archiveStep);
        var reviewToArchive = new Transition("ArchiveFromReview", reviewStep, archiveStep);

        var definition = new WorkflowDefinition(
            DefinitionId.NewId(),
            "DocumentApproval",
            1,
            new[] { startStep, reviewStep, archiveStep },
            new[] { draftToReview, draftToArchive, reviewToArchive });

        var instance = new WorkflowInstance(
            InstanceId.NewId(),
            definition,
            startStep,
            Array.Empty<AuditEntry>());

        // Act
        var available = instance.GetAvailableTransitions();

        // Assert
        Assert.Equal(new[] { draftToReview, draftToArchive }, available);
    }

    [Fact]
    public void GetAvailableTransitions_CalledBeforeMoveToNextStep_ReturnsSameTransitionsAfterMove()
    {
        // Arrange
        var startStep = new WorkflowStep("Draft", StepKind.Start);
        var reviewStep = new WorkflowStep("Review", StepKind.Approval);
        var archiveStep = new WorkflowStep("Archive", StepKind.End);

        var draftToReview = new Transition("SubmitForReview", startStep, reviewStep);
        var draftToArchive = new Transition("DiscardDraft", startStep, archiveStep);
        var reviewToArchive = new Transition("ArchiveFromReview", reviewStep, archiveStep);

        var definition = new WorkflowDefinition(
            DefinitionId.NewId(),
            "DocumentApproval",
            1,
            new[] { startStep, reviewStep, archiveStep },
            new[] { draftToReview, draftToArchive, reviewToArchive });

        var instance = new WorkflowInstance(
            InstanceId.NewId(),
            definition,
            startStep,
            Array.Empty<AuditEntry>());

        var available = instance.GetAvailableTransitions();
        var snapshotBeforeMove = available.ToList();

        // Act
        instance.MoveToNextStep(draftToReview, "alice");

        // Assert
        Assert.Equal(snapshotBeforeMove, available);
        Assert.Equal(new[] { draftToReview, draftToArchive }, available);
    }

    [Fact]
    public void GetAvailableTransitions_WhenCurrentStepIsTerminal_ReturnsEmptyList()
    {
        // Arrange
        var startStep = new WorkflowStep("Draft", StepKind.Start);
        var endStep = new WorkflowStep("Completed", StepKind.End);

        var draftToEnd = new Transition("Complete", startStep, endStep);
        var endToStart = new Transition("Reopen", endStep, startStep);

        var definition = new WorkflowDefinition(
            DefinitionId.NewId(),
            "SimpleWorkflow",
            1,
            new[] { startStep, endStep },
            new[] { draftToEnd, endToStart });

        var instance = new WorkflowInstance(
            InstanceId.NewId(),
            definition,
            startStep,
            Array.Empty<AuditEntry>());

        instance.MoveToNextStep(draftToEnd, "alice");

        // Act
        var available = instance.GetAvailableTransitions();

        // Assert
        Assert.Empty(available);
    }

    [Fact]
    public void MoveToNextStep_WhenTransitionComesFromStaleSnapshotAfterStepChange_ThrowsInvalidTransitionException()
    {
        // Arrange
        var startStep = new WorkflowStep("Draft", StepKind.Start);
        var reviewStep = new WorkflowStep("Review", StepKind.Approval);
        var endStep = new WorkflowStep("Approved", StepKind.End);

        var draftToReview = new Transition("SubmitForReview", startStep, reviewStep);
        var reviewToApproved = new Transition("Approve", reviewStep, endStep);

        var definition = new WorkflowDefinition(
            DefinitionId.NewId(),
            "DocumentApproval",
            1,
            new[] { startStep, reviewStep, endStep },
            new[] { draftToReview, reviewToApproved });

        var instance = new WorkflowInstance(
            InstanceId.NewId(),
            definition,
            startStep,
            Array.Empty<AuditEntry>());

        var staleSnapshot = instance.GetAvailableTransitions();
        var staleTransition = staleSnapshot.Single(t => t == draftToReview);

        instance.MoveToNextStep(draftToReview, "alice");

        // Precondition asserts: instance has moved on, transition is still in Definition.Transitions,
        // and only FromStep no longer matches CurrentStep.
        Assert.Equal(reviewStep, instance.CurrentStep);
        Assert.False(instance.CurrentStep.IsTerminal);
        Assert.Contains(staleTransition, instance.Definition.Transitions);
        Assert.NotEqual(instance.CurrentStep, staleTransition.FromStep);

        // Act & Assert
        Assert.Throws<InvalidTransitionException>(() =>
            instance.MoveToNextStep(staleTransition, "bob"));
    }
}
