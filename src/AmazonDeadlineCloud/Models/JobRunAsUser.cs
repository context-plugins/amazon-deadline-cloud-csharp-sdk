using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record JobRunAsUser
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("posix")]
    public PosixUser? Posix { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("windows")]
    public WindowsUser? Windows { get; init; }

    /// <summary>
    /// Specifies whether the job should run using the queue's system user or if the job should run using the worker agent system user.
    /// </summary>
    [JsonPropertyName("runAs")]
    public required RunAs RunAs
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
