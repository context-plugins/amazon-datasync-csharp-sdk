using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// The authentication protocol that DataSync uses to connect to your SMB file server.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthenticationTypeDescribeLocationSmbResponse>))]
public sealed class AuthenticationTypeDescribeLocationSmbResponse : OpenStringEnum<AuthenticationTypeDescribeLocationSmbResponse>
{
    private AuthenticationTypeDescribeLocationSmbResponse(string value) : base(value)
    {
    }

    public static readonly AuthenticationTypeDescribeLocationSmbResponse Ntlm = new("NTLM");

    public static readonly AuthenticationTypeDescribeLocationSmbResponse Kerberos = new("KERBEROS");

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
