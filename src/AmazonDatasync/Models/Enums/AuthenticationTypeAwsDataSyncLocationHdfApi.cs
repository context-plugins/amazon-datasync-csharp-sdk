using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// The type of authentication used to determine the identity of the user.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthenticationTypeAwsDataSyncLocationHdfApi>))]
public sealed class AuthenticationTypeAwsDataSyncLocationHdfApi : OpenStringEnum<AuthenticationTypeAwsDataSyncLocationHdfApi>
{
    private AuthenticationTypeAwsDataSyncLocationHdfApi(string value) : base(value)
    {
    }

    public static readonly AuthenticationTypeAwsDataSyncLocationHdfApi Simple = new("SIMPLE");

    public static readonly AuthenticationTypeAwsDataSyncLocationHdfApi Kerberos = new("KERBEROS");

    public TResult Match<TResult>(Func<TResult> onSimple, Func<TResult> onKerberos, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Simple => onSimple(),
            _ when this == Kerberos => onKerberos(),
            _ => otherwise(Value)
        };

    public void Match(Action onSimple, Action onKerberos, Action<string> otherwise)
    {
        if (this == Simple) onSimple();
        else if (this == Kerberos) onKerberos();
        else otherwise(Value);
    }
}
