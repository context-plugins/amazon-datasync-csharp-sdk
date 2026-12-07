using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// Specifies the authentication protocol that DataSync uses to connect to your SMB file server. DataSync supports NTLM (default) and KERBEROS authentication. For more information, see Providing DataSync access to SMB file servers.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthenticationTypeAwsDataSyncLocationSmbApi>))]
public sealed class AuthenticationTypeAwsDataSyncLocationSmbApi : OpenStringEnum<AuthenticationTypeAwsDataSyncLocationSmbApi>
{
    private AuthenticationTypeAwsDataSyncLocationSmbApi(string value) : base(value)
    {
    }

    public static readonly AuthenticationTypeAwsDataSyncLocationSmbApi Ntlm = new("NTLM");

    public static readonly AuthenticationTypeAwsDataSyncLocationSmbApi Kerberos = new("KERBEROS");

    public TResult Match<TResult>(Func<TResult> onNtlm, Func<TResult> onKerberos, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ntlm => onNtlm(),
            _ when this == Kerberos => onKerberos(),
            _ => otherwise(Value)
        };

    public void Match(Action onNtlm, Action onKerberos, Action<string> otherwise)
    {
        if (this == Ntlm) onNtlm();
        else if (this == Kerberos) onKerberos();
        else otherwise(Value);
    }
}
