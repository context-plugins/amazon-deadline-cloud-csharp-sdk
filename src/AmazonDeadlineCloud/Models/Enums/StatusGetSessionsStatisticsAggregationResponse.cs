using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The status of the aggregated results. An aggregation may fail or time out if the results are too large. If this happens, you can call the StartSessionsStatisticsAggregation operation after you reduce the aggregation time frame, reduce the number of queues or fleets in the aggregation, or increase the period length. If you call the StartSessionsStatisticsAggregation operation when the status is IN_PROGRESS, you will receive a ThrottlingException.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGetSessionsStatisticsAggregationResponse>))]
public sealed class StatusGetSessionsStatisticsAggregationResponse : OpenStringEnum<StatusGetSessionsStatisticsAggregationResponse>
{
    private StatusGetSessionsStatisticsAggregationResponse(string value) : base(value)
    {
    }

    public static readonly StatusGetSessionsStatisticsAggregationResponse InProgress = new("IN_PROGRESS");

    public static readonly StatusGetSessionsStatisticsAggregationResponse Timeout = new("TIMEOUT");

    public static readonly StatusGetSessionsStatisticsAggregationResponse Failed = new("FAILED");

    public static readonly StatusGetSessionsStatisticsAggregationResponse Completed = new("COMPLETED");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onTimeout,
        Func<TResult> onFailed,
        Func<TResult> onCompleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Timeout => onTimeout(),
            _ when this == Failed => onFailed(),
            _ when this == Completed => onCompleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onTimeout,
        Action onFailed,
        Action onCompleted,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Timeout) onTimeout();
        else if (this == Failed) onFailed();
        else if (this == Completed) onCompleted();
        else otherwise(Value);
    }
}
