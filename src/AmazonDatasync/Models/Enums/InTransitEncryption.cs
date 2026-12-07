using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// Specifies whether you want DataSync to use Transport Layer Security (TLS) 1.2 encryption when it transfers data to or from your Amazon EFS file system. If you specify an access point using AccessPointArn or an IAM role using FileSystemAccessRoleArn, you must set this parameter to TLS1_2.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InTransitEncryption>))]
public sealed class InTransitEncryption : OpenStringEnum<InTransitEncryption>
{
    private InTransitEncryption(string value) : base(value)
    {
    }

    public static readonly InTransitEncryption None = new("NONE");

    public static readonly InTransitEncryption Tls12 = new("TLS1_2");

    public TResult Match<TResult>(Func<TResult> onNone, Func<TResult> onTls12, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Tls12 => onTls12(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onTls12, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Tls12) onTls12();
        else otherwise(Value);
    }
}
