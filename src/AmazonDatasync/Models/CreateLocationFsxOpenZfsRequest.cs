using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Extensions;
using AmazonDatasync.Core.Models;

namespace AmazonDatasync.Models;

public record CreateLocationFsxOpenZfsRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the FSx for OpenZFS file system.
    /// </summary>
    [JsonPropertyName("FsxFilesystemArn")]
    public required string FsxFilesystemArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("Protocol")]
    public required FsxProtocol Protocol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARNs of the security groups that are used to configure the FSx for OpenZFS file system.
    /// </summary>
    [JsonPropertyName("SecurityGroupArns")]
    public required IReadOnlyList<string> SecurityGroupArns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A subdirectory in the location's path that must begin with /fsx. DataSync uses this subdirectory to read or write data (depending on whether the file system is a source or destination location).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Subdirectory")]
    public string? Subdirectory { get; init; }

    /// <summary>
    /// The key-value pair that represents a tag that you want to add to the resource. The value can be an empty string. This value helps you manage, filter, and search for your resources. We recommend that you create a name tag for your location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<TagListEntry>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateLocationFsxOpenZfsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FsxFilesystemArn.ValueEquals(other.FsxFilesystemArn)
            && Protocol.ValueEquals(other.Protocol)
            && SecurityGroupArns.ValueEquals(other.SecurityGroupArns)
            && Subdirectory.ValueEquals(other.Subdirectory)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FsxFilesystemArn);
        hash.AddValue(Protocol);
        hash.AddValue(SecurityGroupArns);
        hash.AddValue(Subdirectory);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
