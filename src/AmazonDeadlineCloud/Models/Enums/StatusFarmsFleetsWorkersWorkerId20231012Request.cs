using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The worker status to update.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusFarmsFleetsWorkersWorkerId20231012Request>))]
public sealed class StatusFarmsFleetsWorkersWorkerId20231012Request : OpenStringEnum<StatusFarmsFleetsWorkersWorkerId20231012Request>
{
    private StatusFarmsFleetsWorkersWorkerId20231012Request(string value) : base(value)
    {
    }

    public static readonly StatusFarmsFleetsWorkersWorkerId20231012Request Started = new("STARTED");

    public static readonly StatusFarmsFleetsWorkersWorkerId20231012Request Stopping = new("STOPPING");

    public static readonly StatusFarmsFleetsWorkersWorkerId20231012Request Stopped = new("STOPPED");

    public TResult Match<TResult>(Func<TResult> onStarted,
        Func<TResult> onStopping,
        Func<TResult> onStopped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Started => onStarted(),
            _ when this == Stopping => onStopping(),
            _ when this == Stopped => onStopped(),
            _ => otherwise(Value)
        };

    public void Match(Action onStarted, Action onStopping, Action onStopped, Action<string> otherwise)
    {
        if (this == Started) onStarted();
        else if (this == Stopping) onStopping();
        else if (this == Stopped) onStopped();
        else otherwise(Value);
    }
}
