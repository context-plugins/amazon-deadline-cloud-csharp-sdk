using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AcceleratorType>))]
public sealed class AcceleratorType : OpenStringEnum<AcceleratorType>
{
    private AcceleratorType(string value) : base(value)
    {
    }

    public static readonly AcceleratorType Gpu = new("gpu");

    public TResult Match<TResult>(Func<TResult> onGpu, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Gpu => onGpu(),
            _ => otherwise(Value)
        };

    public void Match(Action onGpu, Action<string> otherwise)
    {
        if (this == Gpu) onGpu();
        else otherwise(Value);
    }
}
