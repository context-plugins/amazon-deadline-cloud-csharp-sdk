using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record FarmsQueuesJobsJobIdMembersPrincipalId20231012Request
{
    /// <summary>
    /// The member's principal type to associate with the job.
    /// </summary>
    [JsonPropertyName("principalType")]
    public required PrincipalTypeFarmsQueuesJobsJobIdMembersPrincipalId20231012Request PrincipalType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The member's identity store ID to associate with the job.
    /// </summary>
    [JsonPropertyName("identityStoreId")]
    public required string IdentityStoreId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The principal's membership level for the associated job.
    /// </summary>
    [JsonPropertyName("membershipLevel")]
    public required MembershipLevelFarmsQueuesJobsJobIdMembersPrincipalId20231012Request MembershipLevel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Region of the IAM Identity Center instance. If not provided, the service defaults to the Region of the farm.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("identityCenterRegion")]
    public string? IdentityCenterRegion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
