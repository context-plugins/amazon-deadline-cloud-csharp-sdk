using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Search;

/// <summary>
/// The inputs of the SearchWorkers operation.
/// </summary>
public sealed record SearchWorkersRequest
{
    /// <summary>
    /// The farm ID in the workers search.
    /// </summary>
    public required string FarmId { get; init; }

    public FarmsSearchWorkers20231012Request? Body { get; init; }
}
