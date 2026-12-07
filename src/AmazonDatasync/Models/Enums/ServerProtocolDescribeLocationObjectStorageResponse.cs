using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// The protocol that your object storage system uses to communicate.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ServerProtocolDescribeLocationObjectStorageResponse>))]
public sealed class ServerProtocolDescribeLocationObjectStorageResponse : OpenStringEnum<ServerProtocolDescribeLocationObjectStorageResponse>
{
    private ServerProtocolDescribeLocationObjectStorageResponse(string value) : base(value)
    {
    }

    public static readonly ServerProtocolDescribeLocationObjectStorageResponse Https = new("HTTPS");

    public static readonly ServerProtocolDescribeLocationObjectStorageResponse Http = new("HTTP");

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
