using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Extensions;
using AmazonDatasync.Core.Models;
using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Models;

public record DescribeLocationObjectStorageResponse
{
    /// <summary>
    /// The ARN of the object storage system location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationArn")]
    public string? LocationArn { get; init; }

    /// <summary>
    /// The URI of the object storage system location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationUri")]
    public string? LocationUri { get; init; }

    /// <summary>
    /// The access key (for example, a user name) required to authenticate with the object storage system.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccessKey")]
    public string? AccessKey { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FederatedIdentity")]
    public ObjectStorageFederatedIdentityConfig? FederatedIdentity { get; init; }

    /// <summary>
    /// The port that your object storage server accepts inbound network traffic on (for example, port 443).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerPort")]
    public int? ServerPort { get; init; }

    /// <summary>
    /// The protocol that your object storage system uses to communicate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerProtocol")]
    public ServerProtocolDescribeLocationObjectStorageResponse? ServerProtocol { get; init; }

    /// <summary>
    /// The ARNs of the DataSync agents that can connect with your object storage system.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AgentArns")]
    public IReadOnlyList<string>? AgentArns { get; init; }

    /// <summary>
    /// The time that the location was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// The certificate chain for DataSync to authenticate with your object storage system if the system uses a private or self-signed certificate authority (CA).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerCertificate")]
    public string? ServerCertificate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManagedSecretConfig")]
    public ManagedSecretConfig? ManagedSecretConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CmkSecretConfig")]
    public CmkSecretConfig? CmkSecretConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomSecretConfig")]
    public CustomSecretConfig? CustomSecretConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeLocationObjectStorageResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LocationArn.ValueEquals(other.LocationArn)
            && LocationUri.ValueEquals(other.LocationUri)
            && AccessKey.ValueEquals(other.AccessKey)
            && FederatedIdentity.ValueEquals(other.FederatedIdentity)
            && ServerPort.ValueEquals(other.ServerPort)
            && ServerProtocol.ValueEquals(other.ServerProtocol)
            && AgentArns.ValueEquals(other.AgentArns)
            && CreationTime.ValueEquals(other.CreationTime)
            && ServerCertificate.ValueEquals(other.ServerCertificate)
            && ManagedSecretConfig.ValueEquals(other.ManagedSecretConfig)
            && CmkSecretConfig.ValueEquals(other.CmkSecretConfig)
            && CustomSecretConfig.ValueEquals(other.CustomSecretConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LocationArn);
        hash.AddValue(LocationUri);
        hash.AddValue(AccessKey);
        hash.AddValue(FederatedIdentity);
        hash.AddValue(ServerPort);
        hash.AddValue(ServerProtocol);
        hash.AddValue(AgentArns);
        hash.AddValue(CreationTime);
        hash.AddValue(ServerCertificate);
        hash.AddValue(ManagedSecretConfig);
        hash.AddValue(CmkSecretConfig);
        hash.AddValue(CustomSecretConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
