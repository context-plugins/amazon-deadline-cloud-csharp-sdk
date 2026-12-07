using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ResourceType>))]
public sealed class ResourceType : OpenStringEnum<ResourceType>
{
    private ResourceType(string value) : base(value)
    {
    }

    public static readonly ResourceType Farm = new("FARM");

    public static readonly ResourceType Queue = new("QUEUE");

    public static readonly ResourceType Fleet = new("FLEET");

    public static readonly ResourceType Job = new("JOB");

    public TResult Match<TResult>(Func<TResult> onFarm,
        Func<TResult> onQueue,
        Func<TResult> onFleet,
        Func<TResult> onJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Farm => onFarm(),
            _ when this == Queue => onQueue(),
            _ when this == Fleet => onFleet(),
            _ when this == Job => onJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onFarm, Action onQueue, Action onFleet, Action onJob, Action<string> otherwise)
    {
        if (this == Farm) onFarm();
        else if (this == Queue) onQueue();
        else if (this == Fleet) onFleet();
        else if (this == Job) onJob();
        else otherwise(Value);
    }
}
