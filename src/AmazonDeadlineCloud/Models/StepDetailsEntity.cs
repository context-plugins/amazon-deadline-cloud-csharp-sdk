using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record StepDetailsEntity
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

    /// <summary>
    /// The step ID.
    /// </summary>
    [JsonPropertyName("stepId")]
    public required string StepId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The schema version for a step template.
    /// </summary>
    [JsonPropertyName("schemaVersion")]
    public required string SchemaVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The template for a step.
    /// </summary>
    [JsonPropertyName("template")]
    public required IReadOnlyDictionary<string, JsonElement> Template
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// The dependencies for a step.
    /// </summary>
    [JsonPropertyName("dependencies")]
    public required IReadOnlyList<string> Dependencies
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Open Job Description extensions that the step uses. This value is used by the worker agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("extensions")]
    public IReadOnlyList<string>? Extensions { get; init; }

    /// <summary>
    /// The resolved symbol table for the step's expressions, serialized as JSON. This value is used by the worker agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resolvedSymbolTable")]
    public string? ResolvedSymbolTable { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StepDetailsEntity? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobId.ValueEquals(other.JobId)
            && StepId.ValueEquals(other.StepId)
            && SchemaVersion.ValueEquals(other.SchemaVersion)
            && Template.ValueEquals(other.Template)
            && Dependencies.ValueEquals(other.Dependencies)
            && Extensions.ValueEquals(other.Extensions)
            && ResolvedSymbolTable.ValueEquals(other.ResolvedSymbolTable)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobId);
        hash.AddValue(StepId);
        hash.AddValue(SchemaVersion);
        hash.AddValue(Template);
        hash.AddValue(Dependencies);
        hash.AddValue(Extensions);
        hash.AddValue(ResolvedSymbolTable);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
