using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Search;

/// <summary>
/// The inputs of the SearchTasks operation.
/// </summary>
public sealed record SearchTasksRequest
{
    /// <summary>
    /// The farm ID of the task.
    /// </summary>
    public required string FarmId { get; init; }

    public FarmsSearchTasks20231012Request? Body { get; init; }
}
