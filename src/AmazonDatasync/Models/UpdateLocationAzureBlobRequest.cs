using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Extensions;
using AmazonDatasync.Core.Models;
using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Models;

public record UpdateLocationAzureBlobRequest
{
    /// <summary>
    /// Specifies the ARN of the Azure Blob Storage transfer location that you're updating.
    /// </summary>
    [JsonPropertyName("LocationArn")]
    public required string LocationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies path segments if you want to limit your transfer to a virtual directory in your container (for example, /my/images).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Subdirectory")]
    public string? Subdirectory { get; init; }

    /// <summary>
    /// Specifies the authentication method DataSync uses to access your Azure Blob Storage. DataSync can access blob storage using a shared access signature (SAS) or an OpenID Connect (OIDC) token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthenticationType")]
    public AuthenticationType? AuthenticationType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SasConfiguration")]
    public AzureBlobSasConfiguration? SasConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FederatedIdentity")]
    public AzureFederatedIdentityConfig? FederatedIdentity { get; init; }

    /// <summary>
    /// Specifies the type of blob that you want your objects or files to be when transferring them into Azure Blob Storage. Currently, DataSync only supports moving data into Azure Blob Storage as block blobs. For more information on blob types, see the Azure Blob Storage documentation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlobType")]
    public BlobType? BlobType { get; init; }

    /// <summary>
    /// Specifies the access tier that you want your objects or files transferred into. This only applies when using the location as a transfer destination. For more information, see Access tiers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccessTier")]
    public AccessTier? AccessTier { get; init; }

    /// <summary>
    /// (Optional) Specifies the Amazon Resource Name (ARN) of the DataSync agent that can connect with your Azure Blob Storage container. If you are setting up an agentless cross-cloud transfer, you do not need to specify a value for this parameter. You can specify more than one agent. For more information, see Using multiple agents for your transfer. You cannot add or remove agents from a storage location after you initially create it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AgentArns")]
    public IReadOnlyList<string>? AgentArns { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CmkSecretConfig")]
    public CmkSecretConfig? CmkSecretConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomSecretConfig")]
    public CustomSecretConfig? CustomSecretConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateLocationAzureBlobRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LocationArn.ValueEquals(other.LocationArn)
            && Subdirectory.ValueEquals(other.Subdirectory)
            && AuthenticationType.ValueEquals(other.AuthenticationType)
            && SasConfiguration.ValueEquals(other.SasConfiguration)
            && FederatedIdentity.ValueEquals(other.FederatedIdentity)
            && BlobType.ValueEquals(other.BlobType)
            && AccessTier.ValueEquals(other.AccessTier)
            && AgentArns.ValueEquals(other.AgentArns)
            && CmkSecretConfig.ValueEquals(other.CmkSecretConfig)
            && CustomSecretConfig.ValueEquals(other.CustomSecretConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LocationArn);
        hash.AddValue(Subdirectory);
        hash.AddValue(AuthenticationType);
        hash.AddValue(SasConfiguration);
        hash.AddValue(FederatedIdentity);
        hash.AddValue(BlobType);
        hash.AddValue(AccessTier);
        hash.AddValue(AgentArns);
        hash.AddValue(CmkSecretConfig);
        hash.AddValue(CustomSecretConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
