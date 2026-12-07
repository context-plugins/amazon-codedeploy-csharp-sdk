using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Extensions;
using AmazonCodedeploy.Core.Models;

namespace AmazonCodedeploy.Models;

public record BatchGetOnPremisesInstancesOutput
{
    /// <summary>
    /// Information about the on-premises instances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceInfos")]
    public IReadOnlyList<InstanceInfo>? InstanceInfos { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetOnPremisesInstancesOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InstanceInfos.ValueEquals(other.InstanceInfos)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InstanceInfos);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
