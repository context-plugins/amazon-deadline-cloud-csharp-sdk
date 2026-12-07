using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The status of the license endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsDeadlineCloudLicenseEndpointsApi>))]
public sealed class StatusAwsDeadlineCloudLicenseEndpointsApi : OpenStringEnum<StatusAwsDeadlineCloudLicenseEndpointsApi>
{
    private StatusAwsDeadlineCloudLicenseEndpointsApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsDeadlineCloudLicenseEndpointsApi CreateInProgress = new("CREATE_IN_PROGRESS");

    public static readonly StatusAwsDeadlineCloudLicenseEndpointsApi DeleteInProgress = new("DELETE_IN_PROGRESS");

    public static readonly StatusAwsDeadlineCloudLicenseEndpointsApi Ready = new("READY");

    public static readonly StatusAwsDeadlineCloudLicenseEndpointsApi NotReady = new("NOT_READY");

    public TResult Match<TResult>(Func<TResult> onCreateInProgress,
        Func<TResult> onDeleteInProgress,
        Func<TResult> onReady,
        Func<TResult> onNotReady,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreateInProgress => onCreateInProgress(),
            _ when this == DeleteInProgress => onDeleteInProgress(),
            _ when this == Ready => onReady(),
            _ when this == NotReady => onNotReady(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreateInProgress,
        Action onDeleteInProgress,
        Action onReady,
        Action onNotReady,
        Action<string> otherwise)
    {
        if (this == CreateInProgress) onCreateInProgress();
        else if (this == DeleteInProgress) onDeleteInProgress();
        else if (this == Ready) onReady();
        else if (this == NotReady) onNotReady();
        else otherwise(Value);
    }
}
