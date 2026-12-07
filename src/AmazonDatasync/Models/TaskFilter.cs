using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Extensions;
using AmazonDatasync.Core.Models;
using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Models;

public record TaskFilter
{
    /// <summary>
    /// The name of the filter being used. Each API call supports a list of filters that are available for it. For example, LocationId for ListTasks.
    /// </summary>
    [JsonPropertyName("Name")]
    public required Name Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The values that you want to filter for. For example, you might want to display only tasks for a specific destination location.
    /// </summary>
    [JsonPropertyName("Values")]
    public required IReadOnlyList<string> Values
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The operator that is used to compare filter values (for example, Equals or Contains).
    /// </summary>
    [JsonPropertyName("Operator")]
    public required Operator Operator
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TaskFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Values.ValueEquals(other.Values)
            && Operator.ValueEquals(other.Operator)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Values);
        hash.AddValue(Operator);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
