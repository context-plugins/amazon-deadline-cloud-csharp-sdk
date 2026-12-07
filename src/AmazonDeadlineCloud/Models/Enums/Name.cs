using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The name of the chip used by the GPU accelerator. The available GPU accelerators are: t4 - NVIDIA T4 Tensor Core GPU (16 GiB memory) a10g - NVIDIA A10G Tensor Core GPU (24 GiB memory) l4 - NVIDIA L4 Tensor Core GPU (24 GiB memory) l40s - NVIDIA L40S Tensor Core GPU (48 GiB memory) rtx-pro-server-6000 - NVIDIA RTX PRO Server 6000 GPU (96 GiB memory)
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Name>))]
public sealed class Name : OpenStringEnum<Name>
{
    private Name(string value) : base(value)
    {
    }

    public static readonly Name T4 = new("t4");

    public static readonly Name A10G = new("a10g");

    public static readonly Name L4 = new("l4");

    public static readonly Name L40S = new("l40s");

    public static readonly Name RtxProServer6000 = new("rtx-pro-server-6000");

    public TResult Match<TResult>(Func<TResult> onT4,
        Func<TResult> onA10G,
        Func<TResult> onL4,
        Func<TResult> onL40S,
        Func<TResult> onRtxProServer6000,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == T4 => onT4(),
            _ when this == A10G => onA10G(),
            _ when this == L4 => onL4(),
            _ when this == L40S => onL40S(),
            _ when this == RtxProServer6000 => onRtxProServer6000(),
            _ => otherwise(Value)
        };

    public void Match(Action onT4,
        Action onA10G,
        Action onL4,
        Action onL40S,
        Action onRtxProServer6000,
        Action<string> otherwise)
    {
        if (this == T4) onT4();
        else if (this == A10G) onA10G();
        else if (this == L4) onL4();
        else if (this == L40S) onL40S();
        else if (this == RtxProServer6000) onRtxProServer6000();
        else otherwise(Value);
    }
}
