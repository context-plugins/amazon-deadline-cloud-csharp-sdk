using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Budgets;

/// <summary>
/// The inputs of the CreateBudget operation.
/// </summary>
public sealed record CreateBudgetRequest
{
    /// <summary>
    /// The farm ID to include in this budget.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The unique token which the server uses to recognize retries of the same request.
    /// </summary>
    public string? XAmzClientToken { get; init; }

    public FarmsBudgets20231012Request? Body { get; init; }
}
