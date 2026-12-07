using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Budgets;

/// <summary>
/// The inputs of the UpdateBudget operation.
/// </summary>
public sealed record UpdateBudgetRequest
{
    /// <summary>
    /// The farm ID of the budget to update.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The budget ID to update.
    /// </summary>
    public required string BudgetId { get; init; }

    /// <summary>
    /// The unique token which the server uses to recognize retries of the same request.
    /// </summary>
    public string? XAmzClientToken { get; init; }

    public FarmsBudgets20231012RequestUpdateBudget? Body { get; init; }
}
