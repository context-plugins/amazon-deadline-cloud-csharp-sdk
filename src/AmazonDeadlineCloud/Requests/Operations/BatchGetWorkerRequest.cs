using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Operations;

/// <summary>
/// The inputs of the BatchGetWorker operation.
/// </summary>
public sealed record BatchGetWorkerRequest
{
    public BatchGetWorker20231012Request? Body { get; init; }
}
