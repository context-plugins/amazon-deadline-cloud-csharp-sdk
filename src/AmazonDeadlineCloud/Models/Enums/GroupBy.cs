using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<GroupBy>))]
public sealed class GroupBy : OpenStringEnum<GroupBy>
{
    private GroupBy(string value) : base(value)
    {
    }

    public static readonly GroupBy QueueId = new("QUEUE_ID");

    public static readonly GroupBy FleetId = new("FLEET_ID");

    public static readonly GroupBy JobId = new("JOB_ID");

    public static readonly GroupBy UserId = new("USER_ID");

    public static readonly GroupBy UsageType = new("USAGE_TYPE");

    public static readonly GroupBy InstanceType = new("INSTANCE_TYPE");

    public static readonly GroupBy LicenseProduct = new("LICENSE_PRODUCT");

    public TResult Match<TResult>(Func<TResult> onQueueId,
        Func<TResult> onFleetId,
        Func<TResult> onJobId,
        Func<TResult> onUserId,
        Func<TResult> onUsageType,
        Func<TResult> onInstanceType,
        Func<TResult> onLicenseProduct,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == QueueId => onQueueId(),
            _ when this == FleetId => onFleetId(),
            _ when this == JobId => onJobId(),
            _ when this == UserId => onUserId(),
            _ when this == UsageType => onUsageType(),
            _ when this == InstanceType => onInstanceType(),
            _ when this == LicenseProduct => onLicenseProduct(),
            _ => otherwise(Value)
        };

    public void Match(Action onQueueId,
        Action onFleetId,
        Action onJobId,
        Action onUserId,
        Action onUsageType,
        Action onInstanceType,
        Action onLicenseProduct,
        Action<string> otherwise)
    {
        if (this == QueueId) onQueueId();
        else if (this == FleetId) onFleetId();
        else if (this == JobId) onJobId();
        else if (this == UserId) onUserId();
        else if (this == UsageType) onUsageType();
        else if (this == InstanceType) onInstanceType();
        else if (this == LicenseProduct) onLicenseProduct();
        else otherwise(Value);
    }
}
