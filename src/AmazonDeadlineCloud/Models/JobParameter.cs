using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record JobParameter
{
    /// <summary>
    /// A signed integer represented as a string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("int")]
    public string? Int { get; init; }

    /// <summary>
    /// A double precision IEEE-754 floating point number represented as a string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("float")]
    public string? Float { get; init; }

    /// <summary>
    /// A UTF-8 string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("string")]
    public string? String { get; init; }

    /// <summary>
    /// A file system path represented as a string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("path")]
    public string? Path { get; init; }

    /// <summary>
    /// A boolean value represented as a string. Accepted values are true, false, yes, no, on, off, 1, and 0, case-insensitive.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bool")]
    public string? Bool { get; init; }

    /// <summary>
    /// An Open Job Description range expression represented as a string, such as 1-10:2.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rangeExpr")]
    public string? RangeExpr { get; init; }

    /// <summary>
    /// A list of UTF-8 strings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stringList")]
    public IReadOnlyList<string>? StringList { get; init; }

    /// <summary>
    /// A list of file system paths, each represented as a string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pathList")]
    public IReadOnlyList<string>? PathList { get; init; }

    /// <summary>
    /// A list of signed integers, each represented as a string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("intList")]
    public IReadOnlyList<string>? IntList { get; init; }

    /// <summary>
    /// A list of double precision IEEE-754 floating point numbers, each represented as a string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("floatList")]
    public IReadOnlyList<string>? FloatList { get; init; }

    /// <summary>
    /// A list of boolean values, each represented as a string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("boolList")]
    public IReadOnlyList<string>? BoolList { get; init; }

    /// <summary>
    /// A list of lists of signed integers, each represented as a string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("intListList")]
    public IReadOnlyList<IReadOnlyList<string>>? IntListList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(JobParameter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Int.ValueEquals(other.Int)
            && Float.ValueEquals(other.Float)
            && String.ValueEquals(other.String)
            && Path.ValueEquals(other.Path)
            && Bool.ValueEquals(other.Bool)
            && RangeExpr.ValueEquals(other.RangeExpr)
            && StringList.ValueEquals(other.StringList)
            && PathList.ValueEquals(other.PathList)
            && IntList.ValueEquals(other.IntList)
            && FloatList.ValueEquals(other.FloatList)
            && BoolList.ValueEquals(other.BoolList)
            && IntListList.ValueEquals(other.IntListList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Int);
        hash.AddValue(Float);
        hash.AddValue(String);
        hash.AddValue(Path);
        hash.AddValue(Bool);
        hash.AddValue(RangeExpr);
        hash.AddValue(StringList);
        hash.AddValue(PathList);
        hash.AddValue(IntList);
        hash.AddValue(FloatList);
        hash.AddValue(BoolList);
        hash.AddValue(IntListList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
