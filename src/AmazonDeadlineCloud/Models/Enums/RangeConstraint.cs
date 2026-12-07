using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// Specifies whether the chunked ranges must be contiguous or can have gaps between them.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RangeConstraint>))]
public sealed class RangeConstraint : OpenStringEnum<RangeConstraint>
{
    private RangeConstraint(string value) : base(value)
    {
    }

    public static readonly RangeConstraint Contiguous = new("CONTIGUOUS");

    public static readonly RangeConstraint Noncontiguous = new("NONCONTIGUOUS");

    public TResult Match<TResult>(Func<TResult> onContiguous,
        Func<TResult> onNoncontiguous,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Contiguous => onContiguous(),
            _ when this == Noncontiguous => onNoncontiguous(),
            _ => otherwise(Value)
        };

    public void Match(Action onContiguous, Action onNoncontiguous, Action<string> otherwise)
    {
        if (this == Contiguous) onContiguous();
        else if (this == Noncontiguous) onNoncontiguous();
        else otherwise(Value);
    }
}
