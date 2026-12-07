using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Operations;

/// <summary>
/// The inputs of the BatchGetJob operation.
/// </summary>
public sealed record BatchGetJobRequest
{
    public BatchGetJob20231012Request? Body { get; init; }
}
