using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Extensions;
using AmazonCodedeploy.Core.Models;

namespace AmazonCodedeploy.Models;

public record AlarmConfiguration
{
    /// <summary>
    /// Indicates whether the alarm configuration is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; init; }

    /// <summary>
    /// Indicates whether a deployment should continue if information about the current state of alarms cannot be retrieved from Amazon CloudWatch. The default value is false. true: The deployment proceeds even if alarm status information can't be retrieved from Amazon CloudWatch. false: The deployment stops if alarm status information can't be retrieved from Amazon CloudWatch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ignorePollAlarmFailure")]
    public bool? IgnorePollAlarmFailure { get; init; }

    /// <summary>
    /// A list of alarms configured for the deployment or deployment group. A maximum of 10 alarms can be added.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alarms")]
    public IReadOnlyList<Alarm>? Alarms { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AlarmConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Enabled.ValueEquals(other.Enabled)
            && IgnorePollAlarmFailure.ValueEquals(other.IgnorePollAlarmFailure)
            && Alarms.ValueEquals(other.Alarms)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Enabled);
        hash.AddValue(IgnorePollAlarmFailure);
        hash.AddValue(Alarms);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
