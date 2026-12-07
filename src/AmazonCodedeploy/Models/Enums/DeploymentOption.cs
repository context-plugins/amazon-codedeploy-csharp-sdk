using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// Indicates whether to route deployment traffic behind a load balancer.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeploymentOption>))]
public sealed class DeploymentOption : OpenStringEnum<DeploymentOption>
{
    private DeploymentOption(string value) : base(value)
    {
    }

    public static readonly DeploymentOption WithTrafficControl = new("WITH_TRAFFIC_CONTROL");

    public static readonly DeploymentOption WithoutTrafficControl = new("WITHOUT_TRAFFIC_CONTROL");

    public TResult Match<TResult>(Func<TResult> onWithTrafficControl,
        Func<TResult> onWithoutTrafficControl,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == WithTrafficControl => onWithTrafficControl(),
            _ when this == WithoutTrafficControl => onWithoutTrafficControl(),
            _ => otherwise(Value)
        };

    public void Match(Action onWithTrafficControl, Action onWithoutTrafficControl, Action<string> otherwise)
    {
        if (this == WithTrafficControl) onWithTrafficControl();
        else if (this == WithoutTrafficControl) onWithoutTrafficControl();
        else otherwise(Value);
    }
}
