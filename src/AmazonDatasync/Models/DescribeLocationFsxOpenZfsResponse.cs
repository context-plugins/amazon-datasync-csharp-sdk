using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Extensions;
using AmazonDatasync.Core.Models;

namespace AmazonDatasync.Models;

public record DescribeLocationFsxOpenZfsResponse
{
    /// <summary>
    /// The ARN of the FSx for OpenZFS location that was described.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationArn")]
    public string? LocationArn { get; init; }

    /// <summary>
    /// The uniform resource identifier (URI) of the FSx for OpenZFS location that was described. Example: fsxz://us-west-2.fs-1234567890abcdef02/fsx/folderA/folder
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationUri")]
    public string? LocationUri { get; init; }

    /// <summary>
    /// The ARNs of the security groups that are configured for the FSx for OpenZFS file system.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupArns")]
    public IReadOnlyList<string>? SecurityGroupArns { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Protocol")]
    public FsxProtocol? Protocol { get; init; }

    /// <summary>
    /// The time that the FSx for OpenZFS location was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeLocationFsxOpenZfsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LocationArn.ValueEquals(other.LocationArn)
            && LocationUri.ValueEquals(other.LocationUri)
            && SecurityGroupArns.ValueEquals(other.SecurityGroupArns)
            && Protocol.ValueEquals(other.Protocol)
            && CreationTime.ValueEquals(other.CreationTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LocationArn);
        hash.AddValue(LocationUri);
        hash.AddValue(SecurityGroupArns);
        hash.AddValue(Protocol);
        hash.AddValue(CreationTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
