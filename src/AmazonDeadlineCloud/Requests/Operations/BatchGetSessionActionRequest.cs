using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Operations;

/// <summary>
/// The inputs of the BatchGetSessionAction operation.
/// </summary>
public sealed record BatchGetSessionActionRequest
{
    public BatchGetSessionAction20231012Request? Body { get; init; }
}
