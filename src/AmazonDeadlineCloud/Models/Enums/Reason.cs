using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// A string that describes the reason the quota was exceeded.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Reason>))]
public sealed class Reason : OpenStringEnum<Reason>
{
    private Reason(string value) : base(value)
    {
    }

    public static readonly Reason ServiceQuotaExceededException = new("SERVICE_QUOTA_EXCEEDED_EXCEPTION");

    public static readonly Reason KmsKeyLimitExceeded = new("KMS_KEY_LIMIT_EXCEEDED");

    public static readonly Reason DependencyLimitExceeded = new("DEPENDENCY_LIMIT_EXCEEDED");

    public TResult Match<TResult>(Func<TResult> onServiceQuotaExceededException,
        Func<TResult> onKmsKeyLimitExceeded,
        Func<TResult> onDependencyLimitExceeded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ServiceQuotaExceededException => onServiceQuotaExceededException(),
            _ when this == KmsKeyLimitExceeded => onKmsKeyLimitExceeded(),
            _ when this == DependencyLimitExceeded => onDependencyLimitExceeded(),
            _ => otherwise(Value)
        };

    public void Match(Action onServiceQuotaExceededException,
        Action onKmsKeyLimitExceeded,
        Action onDependencyLimitExceeded,
        Action<string> otherwise)
    {
        if (this == ServiceQuotaExceededException) onServiceQuotaExceededException();
        else if (this == KmsKeyLimitExceeded) onKmsKeyLimitExceeded();
        else if (this == DependencyLimitExceeded) onDependencyLimitExceeded();
        else otherwise(Value);
    }
}
