using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// A label that identifies whether the ECS task set is an original target (BLUE) or a replacement target (GREEN).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TaskSetLabel>))]
public sealed class TaskSetLabel : OpenStringEnum<TaskSetLabel>
{
    private TaskSetLabel(string value) : base(value)
    {
    }

    public static readonly TaskSetLabel Blue = new("Blue");

    public static readonly TaskSetLabel Green = new("Green");

    public TResult Match<TResult>(Func<TResult> onBlue, Func<TResult> onGreen, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Blue => onBlue(),
            _ when this == Green => onGreen(),
            _ => otherwise(Value)
        };

    public void Match(Action onBlue, Action onGreen, Action<string> otherwise)
    {
        if (this == Blue) onBlue();
        else if (this == Green) onGreen();
        else otherwise(Value);
    }
}
