using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The Auto Scaling status of the fleet. Either GROWING, STEADY, or SHRINKING.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AutoScalingStatusGetFleetResponse>))]
public sealed class AutoScalingStatusGetFleetResponse : OpenStringEnum<AutoScalingStatusGetFleetResponse>
{
    private AutoScalingStatusGetFleetResponse(string value) : base(value)
    {
    }

    public static readonly AutoScalingStatusGetFleetResponse Growing = new("GROWING");

    public static readonly AutoScalingStatusGetFleetResponse Steady = new("STEADY");

    public static readonly AutoScalingStatusGetFleetResponse Shrinking = new("SHRINKING");

    public TResult Match<TResult>(Func<TResult> onGrowing,
        Func<TResult> onSteady,
        Func<TResult> onShrinking,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Growing => onGrowing(),
            _ when this == Steady => onSteady(),
            _ when this == Shrinking => onShrinking(),
            _ => otherwise(Value)
        };

    public void Match(Action onGrowing, Action onSteady, Action onShrinking, Action<string> otherwise)
    {
        if (this == Growing) onGrowing();
        else if (this == Steady) onSteady();
        else if (this == Shrinking) onShrinking();
        else otherwise(Value);
    }
}
