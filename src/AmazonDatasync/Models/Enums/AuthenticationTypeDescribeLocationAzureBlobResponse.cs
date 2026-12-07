using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// The authentication method DataSync uses to access your Azure Blob Storage. DataSync can access blob storage using a shared access signature (SAS) or an OpenID Connect (OIDC) token.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthenticationTypeDescribeLocationAzureBlobResponse>))]
public sealed class AuthenticationTypeDescribeLocationAzureBlobResponse : OpenStringEnum<AuthenticationTypeDescribeLocationAzureBlobResponse>
{
    private AuthenticationTypeDescribeLocationAzureBlobResponse(string value) : base(value)
    {
    }

    public static readonly AuthenticationTypeDescribeLocationAzureBlobResponse Sas = new("SAS");

    public static readonly AuthenticationTypeDescribeLocationAzureBlobResponse None = new("NONE");

    public static readonly AuthenticationTypeDescribeLocationAzureBlobResponse Oidc = new("OIDC");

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
