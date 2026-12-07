using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Extensions;
using AmazonCodedeploy.Core.Models;
using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Models;

public record ListOnPremisesInstancesInput
{
    /// <summary>
    /// The registration status of the on-premises instances: Deregistered: Include deregistered on-premises instances in the resulting list. Registered: Include registered on-premises instances in the resulting list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("registrationStatus")]
    public RegistrationStatus? RegistrationStatus { get; init; }

    /// <summary>
    /// The on-premises instance tags that are used to restrict the on-premises instance names returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tagFilters")]
    public IReadOnlyList<TagFilter>? TagFilters { get; init; }

    /// <summary>
    /// An identifier returned from the previous list on-premises instances call. It can be used to return the next set of on-premises instances in the list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListOnPremisesInstancesInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RegistrationStatus.ValueEquals(other.RegistrationStatus)
            && TagFilters.ValueEquals(other.TagFilters)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RegistrationStatus);
        hash.AddValue(TagFilters);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
