using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Operations;

/// <summary>
/// The inputs of the BatchGetSession operation.
/// </summary>
public sealed record BatchGetSessionRequest
{
    public BatchGetSession20231012Request? Body { get; init; }
}
