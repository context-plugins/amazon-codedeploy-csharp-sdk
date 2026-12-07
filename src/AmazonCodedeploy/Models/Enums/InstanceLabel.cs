using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// A label that identifies whether the instance is an original target (BLUE) or a replacement target (GREEN).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstanceLabel>))]
public sealed class InstanceLabel : OpenStringEnum<InstanceLabel>
{
    private InstanceLabel(string value) : base(value)
    {
    }

    public static readonly InstanceLabel Blue = new("Blue");

    public static readonly InstanceLabel Green = new("Green");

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
