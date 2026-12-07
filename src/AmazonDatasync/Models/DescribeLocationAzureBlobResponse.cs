using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Extensions;
using AmazonDatasync.Core.Models;
using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Models;

public record DescribeLocationAzureBlobResponse
{
    /// <summary>
    /// The ARN of your Azure Blob Storage transfer location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationArn")]
    public string? LocationArn { get; init; }

    /// <summary>
    /// The URL of the Azure Blob Storage container involved in your transfer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationUri")]
    public string? LocationUri { get; init; }

    /// <summary>
    /// The authentication method DataSync uses to access your Azure Blob Storage. DataSync can access blob storage using a shared access signature (SAS) or an OpenID Connect (OIDC) token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthenticationType")]
    public AuthenticationTypeDescribeLocationAzureBlobResponse? AuthenticationType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FederatedIdentity")]
    public AzureFederatedIdentityConfig? FederatedIdentity { get; init; }

    /// <summary>
    /// The type of blob that you want your objects or files to be when transferring them into Azure Blob Storage. Currently, DataSync only supports moving data into Azure Blob Storage as block blobs. For more information on blob types, see the Azure Blob Storage documentation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlobType")]
    public BlobTypeDescribeLocationAzureBlobResponse? BlobType { get; init; }

    /// <summary>
    /// The access tier that you want your objects or files transferred into. This only applies when using the location as a transfer destination. For more information, see Access tiers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccessTier")]
    public AccessTierDescribeLocationAzureBlobResponse? AccessTier { get; init; }

    /// <summary>
    /// The ARNs of the DataSync agents that can connect with your Azure Blob Storage container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AgentArns")]
    public IReadOnlyList<string>? AgentArns { get; init; }

    /// <summary>
    /// The time that your Azure Blob Storage transfer location was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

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

    public virtual bool Equals(DescribeLocationAzureBlobResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LocationArn.ValueEquals(other.LocationArn)
            && LocationUri.ValueEquals(other.LocationUri)
            && AuthenticationType.ValueEquals(other.AuthenticationType)
            && FederatedIdentity.ValueEquals(other.FederatedIdentity)
            && BlobType.ValueEquals(other.BlobType)
            && AccessTier.ValueEquals(other.AccessTier)
            && AgentArns.ValueEquals(other.AgentArns)
            && CreationTime.ValueEquals(other.CreationTime)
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
        hash.AddValue(AuthenticationType);
        hash.AddValue(FederatedIdentity);
        hash.AddValue(BlobType);
        hash.AddValue(AccessTier);
        hash.AddValue(AgentArns);
        hash.AddValue(CreationTime);
        hash.AddValue(ManagedSecretConfig);
        hash.AddValue(CmkSecretConfig);
        hash.AddValue(CustomSecretConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
