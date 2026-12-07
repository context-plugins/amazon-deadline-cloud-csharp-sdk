using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The data type of the parameter.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAwsDeadlineCloudOperationsApi>))]
public sealed class TypeAwsDeadlineCloudOperationsApi : OpenStringEnum<TypeAwsDeadlineCloudOperationsApi>
{
    private TypeAwsDeadlineCloudOperationsApi(string value) : base(value)
    {
    }

    public static readonly TypeAwsDeadlineCloudOperationsApi Int = new("INT");

    public static readonly TypeAwsDeadlineCloudOperationsApi Float = new("FLOAT");

    public static readonly TypeAwsDeadlineCloudOperationsApi String = new("STRING");

    public static readonly TypeAwsDeadlineCloudOperationsApi Path = new("PATH");

    public static readonly TypeAwsDeadlineCloudOperationsApi ChunkInt = new("CHUNK_INT");

    public TResult Match<TResult>(Func<TResult> onInt,
        Func<TResult> onFloat,
        Func<TResult> onString,
        Func<TResult> onPath,
        Func<TResult> onChunkInt,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Int => onInt(),
            _ when this == Float => onFloat(),
            _ when this == String => onString(),
            _ when this == Path => onPath(),
            _ when this == ChunkInt => onChunkInt(),
            _ => otherwise(Value)
        };

    public void Match(Action onInt,
        Action onFloat,
        Action onString,
        Action onPath,
        Action onChunkInt,
        Action<string> otherwise)
    {
        if (this == Int) onInt();
        else if (this == Float) onFloat();
        else if (this == String) onString();
        else if (this == Path) onPath();
        else if (this == ChunkInt) onChunkInt();
        else otherwise(Value);
    }
}
