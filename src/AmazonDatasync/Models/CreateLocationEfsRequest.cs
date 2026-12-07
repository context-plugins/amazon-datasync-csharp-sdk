using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Extensions;
using AmazonDatasync.Core.Models;
using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Models;

public record CreateLocationEfsRequest
{
    /// <summary>
    /// Specifies a mount path for your Amazon EFS file system. This is where DataSync reads or writes data on your file system (depending on if this is a source or destination location). By default, DataSync uses the root directory (or access point if you provide one by using AccessPointArn). You can also include subdirectories using forward slashes (for example, /path/to/folder).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Subdirectory")]
    public string? Subdirectory { get; init; }

    /// <summary>
    /// Specifies the ARN for your Amazon EFS file system.
    /// </summary>
    [JsonPropertyName("EfsFilesystemArn")]
    public required string EfsFilesystemArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("Ec2Config")]
    public required Ec2Config Ec2Config
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the key-value pair that represents a tag that you want to add to the resource. The value can be an empty string. This value helps you manage, filter, and search for your resources. We recommend that you create a name tag for your location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<TagListEntry>? Tags { get; init; }

    /// <summary>
    /// Specifies the Amazon Resource Name (ARN) of the access point that DataSync uses to mount your Amazon EFS file system. For more information, see Accessing restricted file systems.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccessPointArn")]
    public string? AccessPointArn { get; init; }

    /// <summary>
    /// Specifies an Identity and Access Management (IAM) role that allows DataSync to access your Amazon EFS file system. For information on creating this role, see Creating a DataSync IAM role for file system access.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FileSystemAccessRoleArn")]
    public string? FileSystemAccessRoleArn { get; init; }

    /// <summary>
    /// Specifies whether you want DataSync to use Transport Layer Security (TLS) 1.2 encryption when it transfers data to or from your Amazon EFS file system. If you specify an access point using AccessPointArn or an IAM role using FileSystemAccessRoleArn, you must set this parameter to TLS1_2.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InTransitEncryption")]
    public InTransitEncryption? InTransitEncryption { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateLocationEfsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Subdirectory.ValueEquals(other.Subdirectory)
            && EfsFilesystemArn.ValueEquals(other.EfsFilesystemArn)
            && Ec2Config.ValueEquals(other.Ec2Config)
            && Tags.ValueEquals(other.Tags)
            && AccessPointArn.ValueEquals(other.AccessPointArn)
            && FileSystemAccessRoleArn.ValueEquals(other.FileSystemAccessRoleArn)
            && InTransitEncryption.ValueEquals(other.InTransitEncryption)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Subdirectory);
        hash.AddValue(EfsFilesystemArn);
        hash.AddValue(Ec2Config);
        hash.AddValue(Tags);
        hash.AddValue(AccessPointArn);
        hash.AddValue(FileSystemAccessRoleArn);
        hash.AddValue(InTransitEncryption);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
