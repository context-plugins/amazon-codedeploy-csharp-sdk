using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Extensions;
using AmazonCodedeploy.Core.Models;
using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Models;

public record TriggerConfig
{
    /// <summary>
    /// The name of the notification trigger.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("triggerName")]
    public string? TriggerName { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Amazon Simple Notification Service topic through which notifications about deployment or instance events are sent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("triggerTargetArn")]
    public string? TriggerTargetArn { get; init; }

    /// <summary>
    /// The event type or types for which notifications are triggered.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("triggerEvents")]
    public IReadOnlyList<TriggerEvent>? TriggerEvents { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TriggerConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TriggerName.ValueEquals(other.TriggerName)
            && TriggerTargetArn.ValueEquals(other.TriggerTargetArn)
            && TriggerEvents.ValueEquals(other.TriggerEvents)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TriggerName);
        hash.AddValue(TriggerTargetArn);
        hash.AddValue(TriggerEvents);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
