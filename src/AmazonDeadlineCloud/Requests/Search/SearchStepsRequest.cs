using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Search;

/// <summary>
/// The inputs of the SearchSteps operation.
/// </summary>
public sealed record SearchStepsRequest
{
    /// <summary>
    /// The farm ID to use for the step search.
    /// </summary>
    public required string FarmId { get; init; }

    public FarmsSearchSteps20231012Request? Body { get; init; }
}
