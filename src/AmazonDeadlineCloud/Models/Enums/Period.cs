using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The period to aggregate the statistics.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Period>))]
public sealed class Period : OpenStringEnum<Period>
{
    private Period(string value) : base(value)
    {
    }

    public static readonly Period Hourly = new("HOURLY");

    public static readonly Period Daily = new("DAILY");

    public static readonly Period Weekly = new("WEEKLY");

    public static readonly Period Monthly = new("MONTHLY");

    public TResult Match<TResult>(Func<TResult> onHourly,
        Func<TResult> onDaily,
        Func<TResult> onWeekly,
        Func<TResult> onMonthly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Hourly => onHourly(),
            _ when this == Daily => onDaily(),
            _ when this == Weekly => onWeekly(),
            _ when this == Monthly => onMonthly(),
            _ => otherwise(Value)
        };

    public void Match(Action onHourly, Action onDaily, Action onWeekly, Action onMonthly, Action<string> otherwise)
    {
        if (this == Hourly) onHourly();
        else if (this == Daily) onDaily();
        else if (this == Weekly) onWeekly();
        else if (this == Monthly) onMonthly();
        else otherwise(Value);
    }
}
