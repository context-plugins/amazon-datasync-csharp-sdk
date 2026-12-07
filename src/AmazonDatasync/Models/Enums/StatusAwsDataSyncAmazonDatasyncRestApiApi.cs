using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// Specifies whether to enable or disable your task schedule. Your schedule is enabled by default, but there can be situations where you need to disable it. For example, you might need to pause a recurring transfer to fix an issue with your task or perform maintenance on your storage system. DataSync might disable your schedule automatically if your task fails repeatedly with the same error. For more information, see TaskScheduleDetails.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsDataSyncAmazonDatasyncRestApiApi>))]
public sealed class StatusAwsDataSyncAmazonDatasyncRestApiApi : OpenStringEnum<StatusAwsDataSyncAmazonDatasyncRestApiApi>
{
    private StatusAwsDataSyncAmazonDatasyncRestApiApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsDataSyncAmazonDatasyncRestApiApi Enabled = new("ENABLED");

    public static readonly StatusAwsDataSyncAmazonDatasyncRestApiApi Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
