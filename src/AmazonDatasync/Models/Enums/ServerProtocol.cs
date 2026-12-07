using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// Specifies the protocol that your object storage server uses to communicate. If not specified, the default value is HTTPS.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ServerProtocol>))]
public sealed class ServerProtocol : OpenStringEnum<ServerProtocol>
{
    private ServerProtocol(string value) : base(value)
    {
    }

    public static readonly ServerProtocol Https = new("HTTPS");

    public static readonly ServerProtocol Http = new("HTTP");

    public TResult Match<TResult>(Func<TResult> onHttps, Func<TResult> onHttp, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Https => onHttps(),
            _ when this == Http => onHttp(),
            _ => otherwise(Value)
        };

    public void Match(Action onHttps, Action onHttp, Action<string> otherwise)
    {
        if (this == Https) onHttps();
        else if (this == Http) onHttp();
        else otherwise(Value);
    }
}
