using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Extensions;
using AmazonDatasync.Core.Models;
using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Models;

public record UpdateLocationHdfsRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the source HDFS cluster location.
    /// </summary>
    [JsonPropertyName("LocationArn")]
    public required string LocationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A subdirectory in the HDFS cluster. This subdirectory is used to read data from or write data to the HDFS cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Subdirectory")]
    public string? Subdirectory { get; init; }

    /// <summary>
    /// The NameNode that manages the HDFS namespace. The NameNode performs operations such as opening, closing, and renaming files and directories. The NameNode contains the information to map blocks of data to the DataNodes. The number of NameNodes you can specify depends on the task mode: Enhanced mode – You can specify multiple NameNodes for HDFS High Availability (HA) configurations. Basic mode – You can specify only one NameNode.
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
    /// The user name used to identify the client on the host operating system.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SimpleUser")]
    public string? SimpleUser { get; init; }

    /// <summary>
    /// The Kerberos principal with access to the files and folders on the HDFS cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KerberosPrincipal")]
    public string? KerberosPrincipal { get; init; }

    /// <summary>
    /// The Kerberos key table (keytab) that contains mappings between the defined Kerberos principal and the encrypted keys. You can load the keytab from a file by providing the file's address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KerberosKeytab")]
    public string? KerberosKeytab { get; init; }

    /// <summary>
    /// The krb5.conf file that contains the Kerberos configuration information. You can load the krb5.conf file by providing the file's address. If you're using the CLI, it performs the base64 encoding for you. Otherwise, provide the base64-encoded text.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KerberosKrb5Conf")]
    public string? KerberosKrb5Conf { get; init; }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of the DataSync agents that can connect to your HDFS cluster.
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

    public virtual bool Equals(UpdateLocationHdfsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LocationArn.ValueEquals(other.LocationArn)
            && Subdirectory.ValueEquals(other.Subdirectory)
            && NameNodes.ValueEquals(other.NameNodes)
            && BlockSize.ValueEquals(other.BlockSize)
            && ReplicationFactor.ValueEquals(other.ReplicationFactor)
            && KmsKeyProviderUri.ValueEquals(other.KmsKeyProviderUri)
            && QopConfiguration.ValueEquals(other.QopConfiguration)
            && AuthenticationType.ValueEquals(other.AuthenticationType)
            && SimpleUser.ValueEquals(other.SimpleUser)
            && KerberosPrincipal.ValueEquals(other.KerberosPrincipal)
            && KerberosKeytab.ValueEquals(other.KerberosKeytab)
            && KerberosKrb5Conf.ValueEquals(other.KerberosKrb5Conf)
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
        hash.AddValue(NameNodes);
        hash.AddValue(BlockSize);
        hash.AddValue(ReplicationFactor);
        hash.AddValue(KmsKeyProviderUri);
        hash.AddValue(QopConfiguration);
        hash.AddValue(AuthenticationType);
        hash.AddValue(SimpleUser);
        hash.AddValue(KerberosPrincipal);
        hash.AddValue(KerberosKeytab);
        hash.AddValue(KerberosKrb5Conf);
        hash.AddValue(AgentArns);
        hash.AddValue(CmkSecretConfig);
        hash.AddValue(CustomSecretConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
