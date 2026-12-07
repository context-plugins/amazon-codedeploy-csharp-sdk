using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Extensions;
using AmazonCodedeploy.Core.Models;

namespace AmazonCodedeploy.Models;

public record AddTagsToOnPremisesInstancesInput
{
    /// <summary>
    /// The tag key-value pairs to add to the on-premises instances. Keys and values are both required. Keys cannot be null or empty strings. Value-only tags are not allowed.
    /// </summary>
    [JsonPropertyName("tags")]
    public required IReadOnlyList<Tag> Tags
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The names of the on-premises instances to which to add tags.
    /// </summary>
    [JsonPropertyName("instanceNames")]
    public required IReadOnlyList<string> InstanceNames
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AddTagsToOnPremisesInstancesInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Tags.ValueEquals(other.Tags)
            && InstanceNames.ValueEquals(other.InstanceNames)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Tags);
        hash.AddValue(InstanceNames);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
