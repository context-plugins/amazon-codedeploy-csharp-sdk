using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Enum;

namespace AmazonCodedeploy.Models.Enums;

/// <summary>
/// The type associated with the MinimumHealthyHostsPerZone option.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeMinimumHealthyHostsPerZone>))]
public sealed class TypeMinimumHealthyHostsPerZone : OpenStringEnum<TypeMinimumHealthyHostsPerZone>
{
    private TypeMinimumHealthyHostsPerZone(string value) : base(value)
    {
    }

    public static readonly TypeMinimumHealthyHostsPerZone HostCount = new("HOST_COUNT");

    public static readonly TypeMinimumHealthyHostsPerZone FleetPercent = new("FLEET_PERCENT");

    public TResult Match<TResult>(Func<TResult> onHostCount,
        Func<TResult> onFleetPercent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == HostCount => onHostCount(),
            _ when this == FleetPercent => onFleetPercent(),
            _ => otherwise(Value)
        };

    public void Match(Action onHostCount, Action onFleetPercent, Action<string> otherwise)
    {
        if (this == HostCount) onHostCount();
        else if (this == FleetPercent) onFleetPercent();
        else otherwise(Value);
    }
}
