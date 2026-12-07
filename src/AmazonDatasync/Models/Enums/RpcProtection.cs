using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// The RPC protection setting configured on the HDFS cluster. This setting corresponds to your hadoop.rpc.protection setting in your core-site.xml file on your Hadoop cluster.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RpcProtection>))]
public sealed class RpcProtection : OpenStringEnum<RpcProtection>
{
    private RpcProtection(string value) : base(value)
    {
    }

    public static readonly RpcProtection Disabled = new("DISABLED");

    public static readonly RpcProtection Authentication = new("AUTHENTICATION");

    public static readonly RpcProtection Integrity = new("INTEGRITY");

    public static readonly RpcProtection Privacy = new("PRIVACY");

    public TResult Match<TResult>(Func<TResult> onDisabled,
        Func<TResult> onAuthentication,
        Func<TResult> onIntegrity,
        Func<TResult> onPrivacy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disabled => onDisabled(),
            _ when this == Authentication => onAuthentication(),
            _ when this == Integrity => onIntegrity(),
            _ when this == Privacy => onPrivacy(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisabled,
        Action onAuthentication,
        Action onIntegrity,
        Action onPrivacy,
        Action<string> otherwise)
    {
        if (this == Disabled) onDisabled();
        else if (this == Authentication) onAuthentication();
        else if (this == Integrity) onIntegrity();
        else if (this == Privacy) onPrivacy();
        else otherwise(Value);
    }
}
