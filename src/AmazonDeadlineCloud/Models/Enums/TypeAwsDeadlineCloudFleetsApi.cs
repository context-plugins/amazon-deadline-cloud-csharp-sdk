using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The Amazon EC2 instance type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAwsDeadlineCloudFleetsApi>))]
public sealed class TypeAwsDeadlineCloudFleetsApi : OpenStringEnum<TypeAwsDeadlineCloudFleetsApi>
{
    private TypeAwsDeadlineCloudFleetsApi(string value) : base(value)
    {
    }

    public static readonly TypeAwsDeadlineCloudFleetsApi OnDemand = new("on-demand");

    public static readonly TypeAwsDeadlineCloudFleetsApi Spot = new("spot");

    public static readonly TypeAwsDeadlineCloudFleetsApi WaitAndSave = new("wait-and-save");

    public TResult Match<TResult>(Func<TResult> onOnDemand,
        Func<TResult> onSpot,
        Func<TResult> onWaitAndSave,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OnDemand => onOnDemand(),
            _ when this == Spot => onSpot(),
            _ when this == WaitAndSave => onWaitAndSave(),
            _ => otherwise(Value)
        };

    public void Match(Action onOnDemand, Action onSpot, Action onWaitAndSave, Action<string> otherwise)
    {
        if (this == OnDemand) onOnDemand();
        else if (this == Spot) onSpot();
        else if (this == WaitAndSave) onWaitAndSave();
        else otherwise(Value);
    }
}
