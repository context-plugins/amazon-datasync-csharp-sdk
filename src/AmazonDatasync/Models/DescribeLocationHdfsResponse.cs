using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Extensions;
using AmazonDatasync.Core.Models;
using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Models;

public record DescribeLocationHdfsResponse
{
    /// <summary>
    /// The ARN of the HDFS location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationArn")]
    public string? LocationArn { get; init; }

    /// <summary>
    /// The URI of the HDFS location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocationUri")]
    public string? LocationUri { get; init; }

    /// <summary>
    /// The NameNode that manages the HDFS namespace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NameNodes")]
    public IReadOnlyList<HdfsNameNode>? NameNodes { get; init; }

    /// <summary>
    /// The size of the data blocks to write into the HDFS cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockSize")]
    public int? BlockSize { get; init; }

    /// <summary>
    /// The number of DataNodes to replicate the data to when writing to the HDFS cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationFactor")]
    public int? ReplicationFactor { get; init; }

    /// <summary>
    /// The URI of the HDFS cluster's Key Management Server (KMS).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKeyProviderUri")]
    public string? KmsKeyProviderUri { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QopConfiguration")]
    public QopConfiguration? QopConfiguration { get; init; }

    /// <summary>
    /// The type of authentication used to determine the identity of the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthenticationType")]
    public AuthenticationTypeAwsDataSyncLocationHdfApi? AuthenticationType { get; init; }

    /// <summary>
    /// The user name to identify the client on the host operating system. This parameter is used if the AuthenticationType is defined as SIMPLE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SimpleUser")]
    public string? SimpleUser { get; init; }

    /// <summary>
    /// The Kerberos principal with access to the files and folders on the HDFS cluster. This parameter is used if the AuthenticationType is defined as KERBEROS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KerberosPrincipal")]
    public string? KerberosPrincipal { get; init; }

    /// <summary>
    /// The ARNs of the DataSync agents that can connect with your HDFS cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AgentArns")]
    public IReadOnlyList<string>? AgentArns { get; init; }

    /// <summary>
    /// The time that the HDFS location was created.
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

    public virtual bool Equals(DescribeLocationHdfsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LocationArn.ValueEquals(other.LocationArn)
            && LocationUri.ValueEquals(other.LocationUri)
            && NameNodes.ValueEquals(other.NameNodes)
            && BlockSize.ValueEquals(other.BlockSize)
            && ReplicationFactor.ValueEquals(other.ReplicationFactor)
            && KmsKeyProviderUri.ValueEquals(other.KmsKeyProviderUri)
            && QopConfiguration.ValueEquals(other.QopConfiguration)
            && AuthenticationType.ValueEquals(other.AuthenticationType)
            && SimpleUser.ValueEquals(other.SimpleUser)
            && KerberosPrincipal.ValueEquals(other.KerberosPrincipal)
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
        hash.AddValue(NameNodes);
        hash.AddValue(BlockSize);
        hash.AddValue(ReplicationFactor);
        hash.AddValue(KmsKeyProviderUri);
        hash.AddValue(QopConfiguration);
        hash.AddValue(AuthenticationType);
        hash.AddValue(SimpleUser);
        hash.AddValue(KerberosPrincipal);
        hash.AddValue(AgentArns);
        hash.AddValue(CreationTime);
        hash.AddValue(ManagedSecretConfig);
        hash.AddValue(CmkSecretConfig);
        hash.AddValue(CustomSecretConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
