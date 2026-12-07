using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// Indicates whether to run an in-place deployment or a blue/green deployment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeploymentType>))]
public sealed class DeploymentType : OpenStringEnum<DeploymentType>
{
    private DeploymentType(string value) : base(value)
    {
    }

    public static readonly DeploymentType InPlace = new("IN_PLACE");

    public static readonly DeploymentType BlueGreen = new("BLUE_GREEN");

    public TResult Match<TResult>(Func<TResult> onInPlace,
        Func<TResult> onBlueGreen,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InPlace => onInPlace(),
            _ when this == BlueGreen => onBlueGreen(),
            _ => otherwise(Value)
        };

    public void Match(Action onInPlace, Action onBlueGreen, Action<string> otherwise)
    {
        if (this == InPlace) onInPlace();
        else if (this == BlueGreen) onBlueGreen();
        else otherwise(Value);
    }
}
