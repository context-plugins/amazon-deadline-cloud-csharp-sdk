namespace AmazonDeadlineCloud.Requests.Steps;

/// <summary>
/// The inputs of the GetStep operation.
/// </summary>
public sealed record GetStepRequest
{
    /// <summary>
    /// The farm ID for the step.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The queue ID for the step.
    /// </summary>
    public required string QueueId { get; init; }

    /// <summary>
    /// The job ID for the step.
    /// </summary>
    public required string JobId { get; init; }

    /// <summary>
    /// The step ID.
    /// </summary>
    public required string StepId { get; init; }
}
