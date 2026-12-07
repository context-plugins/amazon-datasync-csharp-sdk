using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Extensions;
using AmazonDatasync.Core.Models;
using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Models;

public record CreateLocationSmbRequest
{
    /// <summary>
    /// Specifies the name of the share exported by your SMB file server where DataSync will read or write data. You can include a subdirectory in the share path (for example, /path/to/subdirectory). Make sure that other SMB clients in your network can also mount this path. To copy all data in the subdirectory, DataSync must be able to mount the SMB share and access all of its data. For more information, see Providing DataSync access to SMB file servers.
    /// </summary>
    [JsonPropertyName("Subdirectory")]
    public required string Subdirectory
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the domain name or IP address (IPv4 or IPv6) of the SMB file server that your DataSync agent connects to. If you're using Kerberos authentication, you must specify a domain name.
    /// </summary>
    [JsonPropertyName("ServerHostname")]
    public required string ServerHostname
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the user that can mount and access the files, folders, and file metadata in your SMB file server. This parameter applies only if AuthenticationType is set to NTLM. For information about choosing a user with the right level of access for your transfer, see Providing DataSync access to SMB file servers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("User")]
    public string? User { get; init; }

    /// <summary>
    /// Specifies the Windows domain name that your SMB file server belongs to. This parameter applies only if AuthenticationType is set to NTLM. If you have multiple domains in your environment, configuring this parameter makes sure that DataSync connects to the right file server.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Domain")]
    public string? Domain { get; init; }

    /// <summary>
    /// Specifies the password of the user who can mount your SMB file server and has permission to access the files and folders involved in your transfer. This parameter applies only if AuthenticationType is set to NTLM.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Password")]
    public string? Password { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CmkSecretConfig")]
    public CmkSecretConfig? CmkSecretConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomSecretConfig")]
    public CustomSecretConfig? CustomSecretConfig { get; init; }

    /// <summary>
    /// Specifies the DataSync agent (or agents) that can connect to your SMB file server. You specify an agent by using its Amazon Resource Name (ARN).
    /// </summary>
    [JsonPropertyName("AgentArns")]
    public required IReadOnlyList<string> AgentArns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MountOptions")]
    public SmbMountOptions? MountOptions { get; init; }

    /// <summary>
    /// Specifies labels that help you categorize, filter, and search for your Amazon Web Services resources. We recommend creating at least a name tag for your location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<TagListEntry>? Tags { get; init; }

    /// <summary>
    /// Specifies the authentication protocol that DataSync uses to connect to your SMB file server. DataSync supports NTLM (default) and KERBEROS authentication. For more information, see Providing DataSync access to SMB file servers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthenticationType")]
    public AuthenticationTypeAwsDataSyncLocationSmbApi? AuthenticationType { get; init; }

    /// <summary>
    /// Specifies the IPv4 or IPv6 addresses for the DNS servers that your SMB file server belongs to. This parameter applies only if AuthenticationType is set to KERBEROS. If you have multiple domains in your environment, configuring this parameter makes sure that DataSync connects to the right SMB file server.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DnsIpAddresses")]
    public IReadOnlyList<string>? DnsIpAddresses { get; init; }

    /// <summary>
    /// Specifies a Kerberos principal, which is an identity in your Kerberos realm that has permission to access the files, folders, and file metadata in your SMB file server. A Kerberos principal might look like HOST/kerberosuser@MYDOMAIN.ORG. Principal names are case sensitive. Your DataSync task execution will fail if the principal that you specify for this parameter doesn’t exactly match the principal that you use to create the keytab file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KerberosPrincipal")]
    public string? KerberosPrincipal { get; init; }

    /// <summary>
    /// Specifies your Kerberos key table (keytab) file, which includes mappings between your Kerberos principal and encryption keys. To avoid task execution errors, make sure that the Kerberos principal that you use to create the keytab file matches exactly what you specify for KerberosPrincipal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KerberosKeytab")]
    public string? KerberosKeytab { get; init; }

    /// <summary>
    /// Specifies a Kerberos configuration file (krb5.conf) that defines your Kerberos realm configuration. The file must be base64 encoded. If you're using the CLI, the encoding is done for you.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KerberosKrb5Conf")]
    public string? KerberosKrb5Conf { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateLocationSmbRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Subdirectory.ValueEquals(other.Subdirectory)
            && ServerHostname.ValueEquals(other.ServerHostname)
            && User.ValueEquals(other.User)
            && Domain.ValueEquals(other.Domain)
            && Password.ValueEquals(other.Password)
            && CmkSecretConfig.ValueEquals(other.CmkSecretConfig)
            && CustomSecretConfig.ValueEquals(other.CustomSecretConfig)
            && AgentArns.ValueEquals(other.AgentArns)
            && MountOptions.ValueEquals(other.MountOptions)
            && Tags.ValueEquals(other.Tags)
            && AuthenticationType.ValueEquals(other.AuthenticationType)
            && DnsIpAddresses.ValueEquals(other.DnsIpAddresses)
            && KerberosPrincipal.ValueEquals(other.KerberosPrincipal)
            && KerberosKeytab.ValueEquals(other.KerberosKeytab)
            && KerberosKrb5Conf.ValueEquals(other.KerberosKrb5Conf)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Subdirectory);
        hash.AddValue(ServerHostname);
        hash.AddValue(User);
        hash.AddValue(Domain);
        hash.AddValue(Password);
        hash.AddValue(CmkSecretConfig);
        hash.AddValue(CustomSecretConfig);
        hash.AddValue(AgentArns);
        hash.AddValue(MountOptions);
        hash.AddValue(Tags);
        hash.AddValue(AuthenticationType);
        hash.AddValue(DnsIpAddresses);
        hash.AddValue(KerberosPrincipal);
        hash.AddValue(KerberosKeytab);
        hash.AddValue(KerberosKrb5Conf);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
