using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsDataSyncTaskExecutionApi>))]
public sealed class XAmzTargetAwsDataSyncTaskExecutionApi : OpenStringEnum<XAmzTargetAwsDataSyncTaskExecutionApi>
{
    private XAmzTargetAwsDataSyncTaskExecutionApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsDataSyncTaskExecutionApi FmrsServiceCancelTaskExecution = new(
        "FmrsService.CancelTaskExecution");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceCancelTaskExecution, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceCancelTaskExecution => onFmrsServiceCancelTaskExecution(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceCancelTaskExecution, Action<string> otherwise)
    {
        if (this == FmrsServiceCancelTaskExecution) onFmrsServiceCancelTaskExecution();
        else otherwise(Value);
    }
}
