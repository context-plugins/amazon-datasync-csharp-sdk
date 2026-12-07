using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Models;
using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Models;

public record UpdateLocationEfsRequest
{
    /// <summary>
    /// Specifies the Amazon Resource Name (ARN) of the Amazon EFS transfer location that you're updating.
    /// </summary>
    [JsonPropertyName("LocationArn")]
    public required string LocationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies a mount path for your Amazon EFS file system. This is where DataSync reads or writes data on your file system (depending on if this is a source or destination location). By default, DataSync uses the root directory (or access point if you provide one by using AccessPointArn). You can also include subdirectories using forward slashes (for example, /path/to/folder).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Subdirectory")]
    public string? Subdirectory { get; init; }

    /// <summary>
    /// Specifies the Amazon Resource Name (ARN) of the access point that DataSync uses to mount your Amazon EFS file system. For more information, see Accessing restricted Amazon EFS file systems.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccessPointArn")]
    public string? AccessPointArn { get; init; }

    /// <summary>
    /// Specifies an Identity and Access Management (IAM) role that allows DataSync to access your Amazon EFS file system. For information on creating this role, see Creating a DataSync IAM role for Amazon EFS file system access.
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
}
