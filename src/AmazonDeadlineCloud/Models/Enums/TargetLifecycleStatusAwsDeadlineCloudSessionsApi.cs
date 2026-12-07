using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The life cycle status with which the session started.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TargetLifecycleStatusAwsDeadlineCloudSessionsApi>))]
public sealed class TargetLifecycleStatusAwsDeadlineCloudSessionsApi : OpenStringEnum<TargetLifecycleStatusAwsDeadlineCloudSessionsApi>
{
    private TargetLifecycleStatusAwsDeadlineCloudSessionsApi(string value) : base(value)
    {
    }

    public static readonly TargetLifecycleStatusAwsDeadlineCloudSessionsApi Ended = new("ENDED");

    public TResult Match<TResult>(Func<TResult> onEnded, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ended => onEnded(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnded, Action<string> otherwise)
    {
        if (this == Ended) onEnded();
        else otherwise(Value);
    }
}
