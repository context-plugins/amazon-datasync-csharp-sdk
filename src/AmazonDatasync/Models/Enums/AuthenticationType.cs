using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// Specifies the authentication method DataSync uses to access your Azure Blob Storage. DataSync can access blob storage using a shared access signature (SAS) or an OpenID Connect (OIDC) token.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthenticationType>))]
public sealed class AuthenticationType : OpenStringEnum<AuthenticationType>
{
    private AuthenticationType(string value) : base(value)
    {
    }

    public static readonly AuthenticationType Sas = new("SAS");

    public static readonly AuthenticationType None = new("NONE");

    public static readonly AuthenticationType Oidc = new("OIDC");

    public TResult Match<TResult>(Func<TResult> onSas,
        Func<TResult> onNone,
        Func<TResult> onOidc,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sas => onSas(),
            _ when this == None => onNone(),
            _ when this == Oidc => onOidc(),
            _ => otherwise(Value)
        };

    public void Match(Action onSas, Action onNone, Action onOidc, Action<string> otherwise)
    {
        if (this == Sas) onSas();
        else if (this == None) onNone();
        else if (this == Oidc) onOidc();
        else otherwise(Value);
    }
}
