namespace AmazonDeadlineCloud.Requests.Budgets;

/// <summary>
/// The inputs of the DeleteBudget operation.
/// </summary>
public sealed record DeleteBudgetRequest
{
    /// <summary>
    /// The farm ID of the farm to remove from the budget.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The budget ID of the budget to delete.
    /// </summary>
    public required string BudgetId { get; init; }
}
