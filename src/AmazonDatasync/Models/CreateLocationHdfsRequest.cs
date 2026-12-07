using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Extensions;
using AmazonDatasync.Core.Models;
using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Models;

public record CreateLocationHdfsRequest
{
    /// <summary>
    /// A subdirectory in the HDFS cluster. This subdirectory is used to read data from or write data to the HDFS cluster. If the subdirectory isn't specified, it will default to /.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Subdirectory")]
    public string? Subdirectory { get; init; }

    /// <summary>
    /// The NameNode that manages the HDFS namespace. The NameNode performs operations such as opening, closing, and renaming files and directories. The NameNode contains the information to map blocks of data to the DataNodes. The number of NameNodes you can specify depends on the task mode: Enhanced mode – You can specify multiple NameNodes for HDFS High Availability (HA) configurations. Basic mode – You can specify only one NameNode.
    /// </summary>
    [JsonPropertyName("NameNodes")]
    public required IReadOnlyList<HdfsNameNode> NameNodes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The size of data blocks to write into the HDFS cluster. The block size must be a multiple of 512 bytes. The default block size is 128 mebibytes (MiB).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockSize")]
    public int? BlockSize { get; init; }

    /// <summary>
    /// The number of DataNodes to replicate the data to when writing to the HDFS cluster. By default, data is replicated to three DataNodes.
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
    [JsonPropertyName("AuthenticationType")]
    public required AuthenticationTypeAwsDataSyncLocationHdfApi AuthenticationType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The user name used to identify the client on the host operating system. If SIMPLE is specified for AuthenticationType, this parameter is required.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SimpleUser")]
    public string? SimpleUser { get; init; }

    /// <summary>
    /// The Kerberos principal with access to the files and folders on the HDFS cluster. If KERBEROS is specified for AuthenticationType, this parameter is required.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KerberosPrincipal")]
    public string? KerberosPrincipal { get; init; }

    /// <summary>
    /// The Kerberos key table (keytab) that contains mappings between the defined Kerberos principal and the encrypted keys. You can load the keytab from a file by providing the file's address. If KERBEROS is specified for AuthenticationType, this parameter is required.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KerberosKeytab")]
    public string? KerberosKeytab { get; init; }

    /// <summary>
    /// The krb5.conf file that contains the Kerberos configuration information. You can load the krb5.conf file by providing the file's address. If you're using the CLI, it performs the base64 encoding for you. Otherwise, provide the base64-encoded text. If KERBEROS is specified for AuthenticationType, this parameter is required.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KerberosKrb5Conf")]
    public string? KerberosKrb5Conf { get; init; }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of the DataSync agents that can connect to your HDFS cluster.
    /// </summary>
    [JsonPropertyName("AgentArns")]
    public required IReadOnlyList<string> AgentArns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The key-value pair that represents the tag that you want to add to the location. The value can be an empty string. We recommend using tags to name your resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<TagListEntry>? Tags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CmkSecretConfig")]
    public CmkSecretConfig? CmkSecretConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomSecretConfig")]
    public CustomSecretConfig? CustomSecretConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateLocationHdfsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Subdirectory.ValueEquals(other.Subdirectory)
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
            && Tags.ValueEquals(other.Tags)
            && CmkSecretConfig.ValueEquals(other.CmkSecretConfig)
            && CustomSecretConfig.ValueEquals(other.CustomSecretConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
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
        hash.AddValue(Tags);
        hash.AddValue(CmkSecretConfig);
        hash.AddValue(CustomSecretConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
