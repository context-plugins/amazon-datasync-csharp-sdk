using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Extensions;
using AmazonDatasync.Core.Models;

namespace AmazonDatasync.Models;

public record PrivateLinkConfig
{
    /// <summary>
    /// Specifies the ID of the VPC service endpoint that's recorded for your agent. The endpoint ID is informational and isn't verified by DataSync. Your agent communicates through the private IP address in PrivateLinkEndpoint, which is set when you activate the agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcEndpointId")]
    public string? VpcEndpointId { get; init; }

    /// <summary>
    /// Specifies the VPC endpoint provided by Amazon Web Services PrivateLink that your agent connects to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateLinkEndpoint")]
    public string? PrivateLinkEndpoint { get; init; }

    /// <summary>
    /// Specifies the ARN of the subnet where DataSync creates the network interfaces that handle data transfer traffic for your tasks. You can only specify one ARN. The subnet doesn't have to be the subnet that contains your VPC endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetArns")]
    public IReadOnlyList<string>? SubnetArns { get; init; }

    /// <summary>
    /// Specifies the Amazon Resource Names (ARN) of the security group that provides DataSync access to your VPC endpoint. You can only specify one ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupArns")]
    public IReadOnlyList<string>? SecurityGroupArns { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PrivateLinkConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VpcEndpointId.ValueEquals(other.VpcEndpointId)
            && PrivateLinkEndpoint.ValueEquals(other.PrivateLinkEndpoint)
            && SubnetArns.ValueEquals(other.SubnetArns)
            && SecurityGroupArns.ValueEquals(other.SecurityGroupArns)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VpcEndpointId);
        hash.AddValue(PrivateLinkEndpoint);
        hash.AddValue(SubnetArns);
        hash.AddValue(SecurityGroupArns);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
