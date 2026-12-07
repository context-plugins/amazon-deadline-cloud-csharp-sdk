using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Requests.Budgets;

/// <summary>
/// The inputs of the ListBudgets operation.
/// </summary>
public sealed record ListBudgetsRequest
{
    /// <summary>
    /// The farm ID associated with the budgets.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The token for the next set of results, or null to start from the beginning.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return. Use this parameter with NextToken to get results as a set of sequential pages.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The status to list for the budgets.
    /// </summary>
    public StatusListBudgets? Status { get; init; }
}
