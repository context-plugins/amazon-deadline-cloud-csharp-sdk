using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record FarmsQueuesJobs20231012Request
{
    /// <summary>
    /// The job template to use for this job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("template")]
    public string? Template { get; init; }

    /// <summary>
    /// The file type for the job template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("templateType")]
    public TemplateTypeAwsDeadlineCloudJobsApi? TemplateType { get; init; }

    /// <summary>
    /// The priority of the job. The highest priority (first scheduled) is 100. When two jobs have the same priority, the oldest job is scheduled first.
    /// </summary>
    [JsonPropertyName("priority")]
    public required int Priority { get; init; }

    /// <summary>
    /// The parameters for the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameters")]
    public IReadOnlyDictionary<string, JobParameter>? Parameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attachments")]
    public Attachments? Attachments { get; init; }

    /// <summary>
    /// The storage profile ID for the storage profile to connect to the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageProfileId")]
    public string? StorageProfileId { get; init; }

    /// <summary>
    /// The initial job status when it is created. Jobs that are created with a SUSPENDED status will not run until manually requeued.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetTaskRunStatus")]
    public TargetTaskRunStatusFarmsQueuesJobs20231012Request? TargetTaskRunStatus { get; init; }

    /// <summary>
    /// The number of task failures before the job stops running and is marked as FAILED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxFailedTasksCount")]
    public int? MaxFailedTasksCount { get; init; }

    /// <summary>
    /// The maximum number of retries for each task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxRetriesPerTask")]
    public int? MaxRetriesPerTask { get; init; }

    /// <summary>
    /// The maximum number of worker hosts that can concurrently process a job. When the maxWorkerCount is reached, no more workers will be assigned to process the job, even if the fleets assigned to the job's queue has available workers. You can't set the maxWorkerCount to 0. If you set it to -1, there is no maximum number of workers. If you don't specify the maxWorkerCount, Deadline Cloud won't throttle the number of workers used to process the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxWorkerCount")]
    public int? MaxWorkerCount { get; init; }

    /// <summary>
    /// The job ID for the source job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceJobId")]
    public string? SourceJobId { get; init; }

    /// <summary>
    /// A custom name to override the job name derived from the job template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nameOverride")]
    public string? NameOverride { get; init; }

    /// <summary>
    /// A custom description to override the job description derived from the job template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("descriptionOverride")]
    public string? DescriptionOverride { get; init; }

    /// <summary>
    /// The tags to add to your job. Each tag consists of a tag key and a tag value. Tag keys and values are both required, but tag values can be empty strings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FarmsQueuesJobs20231012Request? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Template.ValueEquals(other.Template)
            && TemplateType.ValueEquals(other.TemplateType)
            && Priority.ValueEquals(other.Priority)
            && Parameters.ValueEquals(other.Parameters)
            && Attachments.ValueEquals(other.Attachments)
            && StorageProfileId.ValueEquals(other.StorageProfileId)
            && TargetTaskRunStatus.ValueEquals(other.TargetTaskRunStatus)
            && MaxFailedTasksCount.ValueEquals(other.MaxFailedTasksCount)
            && MaxRetriesPerTask.ValueEquals(other.MaxRetriesPerTask)
            && MaxWorkerCount.ValueEquals(other.MaxWorkerCount)
            && SourceJobId.ValueEquals(other.SourceJobId)
            && NameOverride.ValueEquals(other.NameOverride)
            && DescriptionOverride.ValueEquals(other.DescriptionOverride)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Template);
        hash.AddValue(TemplateType);
        hash.AddValue(Priority);
        hash.AddValue(Parameters);
        hash.AddValue(Attachments);
        hash.AddValue(StorageProfileId);
        hash.AddValue(TargetTaskRunStatus);
        hash.AddValue(MaxFailedTasksCount);
        hash.AddValue(MaxRetriesPerTask);
        hash.AddValue(MaxWorkerCount);
        hash.AddValue(SourceJobId);
        hash.AddValue(NameOverride);
        hash.AddValue(DescriptionOverride);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
