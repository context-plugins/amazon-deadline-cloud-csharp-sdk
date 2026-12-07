using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record JobDetailsEntity
{
    /// <summary>
    /// The job ID.
    /// </summary>
    [JsonPropertyName("jobId")]
    public required string JobId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobAttachmentSettings")]
    public JobDetailsJobAttachmentSettings? JobAttachmentSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobRunAsUser")]
    public JobRunAsUser? JobRunAsUser { get; init; }

    /// <summary>
    /// The log group name.
    /// </summary>
    [JsonPropertyName("logGroupName")]
    public required string LogGroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The queue role ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queueRoleArn")]
    public string? QueueRoleArn { get; init; }

    /// <summary>
    /// The parameters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameters")]
    public IReadOnlyDictionary<string, JobParameter>? Parameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The schema version.
    /// </summary>
    [JsonPropertyName("schemaVersion")]
    public required string SchemaVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Open Job Description extensions that the job template uses. This value is used by the worker agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("extensions")]
    public IReadOnlyList<string>? Extensions { get; init; }

    /// <summary>
    /// The path mapping rules.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pathMappingRules")]
    public IReadOnlyList<PathMappingRule>? PathMappingRules { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(JobDetailsEntity? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobId.ValueEquals(other.JobId)
            && JobAttachmentSettings.ValueEquals(other.JobAttachmentSettings)
            && JobRunAsUser.ValueEquals(other.JobRunAsUser)
            && LogGroupName.ValueEquals(other.LogGroupName)
            && QueueRoleArn.ValueEquals(other.QueueRoleArn)
            && Parameters.ValueEquals(other.Parameters)
            && SchemaVersion.ValueEquals(other.SchemaVersion)
            && Extensions.ValueEquals(other.Extensions)
            && PathMappingRules.ValueEquals(other.PathMappingRules)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobId);
        hash.AddValue(JobAttachmentSettings);
        hash.AddValue(JobRunAsUser);
        hash.AddValue(LogGroupName);
        hash.AddValue(QueueRoleArn);
        hash.AddValue(Parameters);
        hash.AddValue(SchemaVersion);
        hash.AddValue(Extensions);
        hash.AddValue(PathMappingRules);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
