using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The Auto Scaling mode for the customer managed fleet.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Mode>))]
public sealed class Mode : OpenStringEnum<Mode>
{
    private Mode(string value) : base(value)
    {
    }

    public static readonly Mode NoScaling = new("NO_SCALING");

    public static readonly Mode EventBasedAutoScaling = new("EVENT_BASED_AUTO_SCALING");

    public TResult Match<TResult>(Func<TResult> onNoScaling,
        Func<TResult> onEventBasedAutoScaling,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NoScaling => onNoScaling(),
            _ when this == EventBasedAutoScaling => onEventBasedAutoScaling(),
            _ => otherwise(Value)
        };

    public void Match(Action onNoScaling, Action onEventBasedAutoScaling, Action<string> otherwise)
    {
        if (this == NoScaling) onNoScaling();
        else if (this == EventBasedAutoScaling) onEventBasedAutoScaling();
        else otherwise(Value);
    }
}
