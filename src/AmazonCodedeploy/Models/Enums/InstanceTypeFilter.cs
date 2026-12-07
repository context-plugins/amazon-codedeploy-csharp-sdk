using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<InstanceTypeFilter>))]
public sealed class InstanceTypeFilter : OpenStringEnum<InstanceTypeFilter>
{
    private InstanceTypeFilter(string value) : base(value)
    {
    }

    public static readonly InstanceTypeFilter Blue = new("Blue");

    public static readonly InstanceTypeFilter Green = new("Green");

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
