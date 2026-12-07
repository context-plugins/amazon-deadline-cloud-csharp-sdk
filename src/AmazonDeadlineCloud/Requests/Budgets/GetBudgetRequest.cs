namespace AmazonDeadlineCloud.Requests.Budgets;

/// <summary>
/// The inputs of the GetBudget operation.
/// </summary>
public sealed record GetBudgetRequest
{
    /// <summary>
    /// The farm ID of the farm connected to the budget.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The budget ID.
    /// </summary>
    public required string BudgetId { get; init; }
}
