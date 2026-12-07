using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Operations;

/// <summary>
/// The inputs of the BatchGetTask operation.
/// </summary>
public sealed record BatchGetTaskRequest
{
    public BatchGetTask20231012Request? Body { get; init; }
}
