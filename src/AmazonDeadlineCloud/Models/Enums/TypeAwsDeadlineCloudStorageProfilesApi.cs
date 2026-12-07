using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The type of file.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAwsDeadlineCloudStorageProfilesApi>))]
public sealed class TypeAwsDeadlineCloudStorageProfilesApi : OpenStringEnum<TypeAwsDeadlineCloudStorageProfilesApi>
{
    private TypeAwsDeadlineCloudStorageProfilesApi(string value) : base(value)
    {
    }

    public static readonly TypeAwsDeadlineCloudStorageProfilesApi Shared = new("SHARED");

    public static readonly TypeAwsDeadlineCloudStorageProfilesApi Local = new("LOCAL");

    public TResult Match<TResult>(Func<TResult> onShared, Func<TResult> onLocal, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Shared => onShared(),
            _ when this == Local => onLocal(),
            _ => otherwise(Value)
        };

    public void Match(Action onShared, Action onLocal, Action<string> otherwise)
    {
        if (this == Shared) onShared();
        else if (this == Local) onLocal();
        else otherwise(Value);
    }
}
