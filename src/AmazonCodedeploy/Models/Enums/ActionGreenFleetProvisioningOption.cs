using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// The method used to add instances to a replacement environment. DISCOVER_EXISTING: Use instances that already exist or will be created manually. COPY_AUTO_SCALING_GROUP: Use settings from a specified Auto Scaling group to define and create instances in a new Auto Scaling group.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionGreenFleetProvisioningOption>))]
public sealed class ActionGreenFleetProvisioningOption : OpenStringEnum<ActionGreenFleetProvisioningOption>
{
    private ActionGreenFleetProvisioningOption(string value) : base(value)
    {
    }

    public static readonly ActionGreenFleetProvisioningOption DiscoverExisting = new("DISCOVER_EXISTING");

    public static readonly ActionGreenFleetProvisioningOption CopyAutoScalingGroup = new("COPY_AUTO_SCALING_GROUP");

    public TResult Match<TResult>(Func<TResult> onDiscoverExisting,
        Func<TResult> onCopyAutoScalingGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DiscoverExisting => onDiscoverExisting(),
            _ when this == CopyAutoScalingGroup => onCopyAutoScalingGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onDiscoverExisting, Action onCopyAutoScalingGroup, Action<string> otherwise)
    {
        if (this == DiscoverExisting) onDiscoverExisting();
        else if (this == CopyAutoScalingGroup) onCopyAutoScalingGroup();
        else otherwise(Value);
    }
}
