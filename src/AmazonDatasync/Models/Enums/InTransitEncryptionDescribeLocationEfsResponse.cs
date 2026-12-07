using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// Indicates whether DataSync uses Transport Layer Security (TLS) encryption when transferring data to or from the Amazon EFS file system.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InTransitEncryptionDescribeLocationEfsResponse>))]
public sealed class InTransitEncryptionDescribeLocationEfsResponse : OpenStringEnum<InTransitEncryptionDescribeLocationEfsResponse>
{
    private InTransitEncryptionDescribeLocationEfsResponse(string value) : base(value)
    {
    }

    public static readonly InTransitEncryptionDescribeLocationEfsResponse None = new("NONE");

    public static readonly InTransitEncryptionDescribeLocationEfsResponse Tls12 = new("TLS1_2");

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
