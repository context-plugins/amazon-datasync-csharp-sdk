using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsDataSyncAmazonDatasyncRestApiApi>))]
public sealed class XAmzTargetAwsDataSyncAmazonDatasyncRestApiApi : OpenStringEnum<XAmzTargetAwsDataSyncAmazonDatasyncRestApiApi>
{
    private XAmzTargetAwsDataSyncAmazonDatasyncRestApiApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsDataSyncAmazonDatasyncRestApiApi FmrsServiceStartTaskExecution = new(
        "FmrsService.StartTaskExecution");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceStartTaskExecution, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceStartTaskExecution => onFmrsServiceStartTaskExecution(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceStartTaskExecution, Action<string> otherwise)
    {
        if (this == FmrsServiceStartTaskExecution) onFmrsServiceStartTaskExecution();
        else otherwise(Value);
    }
}
