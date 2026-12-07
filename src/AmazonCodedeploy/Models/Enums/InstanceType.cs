using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// Information about which environment an instance belongs to in a blue/green deployment. BLUE: The instance is part of the original environment. GREEN: The instance is part of the replacement environment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstanceType>))]
public sealed class InstanceType : OpenStringEnum<InstanceType>
{
    private InstanceType(string value) : base(value)
    {
    }

    public static readonly InstanceType Blue = new("Blue");

    public static readonly InstanceType Green = new("Green");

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
