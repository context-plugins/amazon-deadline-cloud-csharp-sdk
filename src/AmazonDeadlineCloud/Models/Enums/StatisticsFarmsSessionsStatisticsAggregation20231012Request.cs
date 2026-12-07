using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatisticsFarmsSessionsStatisticsAggregation20231012Request>))]
public sealed class StatisticsFarmsSessionsStatisticsAggregation20231012Request : OpenStringEnum<StatisticsFarmsSessionsStatisticsAggregation20231012Request>
{
    private StatisticsFarmsSessionsStatisticsAggregation20231012Request(string value) : base(value)
    {
    }

    public static readonly StatisticsFarmsSessionsStatisticsAggregation20231012Request Sum = new("SUM");

    public static readonly StatisticsFarmsSessionsStatisticsAggregation20231012Request Min = new("MIN");

    public static readonly StatisticsFarmsSessionsStatisticsAggregation20231012Request Max = new("MAX");

    public static readonly StatisticsFarmsSessionsStatisticsAggregation20231012Request Avg = new("AVG");

    public TResult Match<TResult>(Func<TResult> onSum,
        Func<TResult> onMin,
        Func<TResult> onMax,
        Func<TResult> onAvg,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sum => onSum(),
            _ when this == Min => onMin(),
            _ when this == Max => onMax(),
            _ when this == Avg => onAvg(),
            _ => otherwise(Value)
        };

    public void Match(Action onSum, Action onMin, Action onMax, Action onAvg, Action<string> otherwise)
    {
        if (this == Sum) onSum();
        else if (this == Min) onMin();
        else if (this == Max) onMax();
        else if (this == Avg) onAvg();
        else otherwise(Value);
    }
}
