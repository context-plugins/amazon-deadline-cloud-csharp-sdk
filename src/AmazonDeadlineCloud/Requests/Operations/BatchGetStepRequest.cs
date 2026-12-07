using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Operations;

/// <summary>
/// The inputs of the BatchGetStep operation.
/// </summary>
public sealed record BatchGetStepRequest
{
    public BatchGetStep20231012Request? Body { get; init; }
}
