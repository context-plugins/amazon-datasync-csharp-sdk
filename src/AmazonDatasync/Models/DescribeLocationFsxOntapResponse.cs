using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Extensions;
using AmazonDatasync.Core.Models;

namespace AmazonDatasync.Models;

public record DescribeLocationFsxOntapResponse
{
    /// <summary>
    /// The time that the location was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// The ARN of the FSx for ONTAP file system location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationArn")]
    public string? LocationArn { get; init; }

    /// <summary>
    /// The uniform resource identifier (URI) of the FSx for ONTAP file system location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationUri")]
    public string? LocationUri { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Protocol")]
    public FsxProtocol? Protocol { get; init; }

    /// <summary>
    /// The security groups that DataSync uses to access your FSx for ONTAP file system.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupArns")]
    public IReadOnlyList<string>? SecurityGroupArns { get; init; }

    /// <summary>
    /// The ARN of the storage virtual machine (SVM) on your FSx for ONTAP file system where you're copying data to or from.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageVirtualMachineArn")]
    public string? StorageVirtualMachineArn { get; init; }

    /// <summary>
    /// The ARN of the FSx for ONTAP file system.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FsxFilesystemArn")]
    public string? FsxFilesystemArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeLocationFsxOntapResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CreationTime.ValueEquals(other.CreationTime)
            && LocationArn.ValueEquals(other.LocationArn)
            && LocationUri.ValueEquals(other.LocationUri)
            && Protocol.ValueEquals(other.Protocol)
            && SecurityGroupArns.ValueEquals(other.SecurityGroupArns)
            && StorageVirtualMachineArn.ValueEquals(other.StorageVirtualMachineArn)
            && FsxFilesystemArn.ValueEquals(other.FsxFilesystemArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CreationTime);
        hash.AddValue(LocationArn);
        hash.AddValue(LocationUri);
        hash.AddValue(Protocol);
        hash.AddValue(SecurityGroupArns);
        hash.AddValue(StorageVirtualMachineArn);
        hash.AddValue(FsxFilesystemArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
