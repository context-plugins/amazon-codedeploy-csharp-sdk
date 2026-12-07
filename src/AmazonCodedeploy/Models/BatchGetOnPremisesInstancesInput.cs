using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Extensions;
using AmazonCodedeploy.Core.Models;

namespace AmazonCodedeploy.Models;

public record BatchGetOnPremisesInstancesInput
{
    /// <summary>
    /// The names of the on-premises instances about which to get information. The maximum number of instance names you can specify is 25.
    /// </summary>
    [JsonPropertyName("instanceNames")]
    public required IReadOnlyList<string> InstanceNames
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetOnPremisesInstancesInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InstanceNames.ValueEquals(other.InstanceNames)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InstanceNames);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
