using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// The data transfer protection setting configured on the HDFS cluster. This setting corresponds to your dfs.data.transfer.protection setting in the hdfs-site.xml file on your Hadoop cluster.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DataTransferProtection>))]
public sealed class DataTransferProtection : OpenStringEnum<DataTransferProtection>
{
    private DataTransferProtection(string value) : base(value)
    {
    }

    public static readonly DataTransferProtection Disabled = new("DISABLED");

    public static readonly DataTransferProtection Authentication = new("AUTHENTICATION");

    public static readonly DataTransferProtection Integrity = new("INTEGRITY");

    public static readonly DataTransferProtection Privacy = new("PRIVACY");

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
