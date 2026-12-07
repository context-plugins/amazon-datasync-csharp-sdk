using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateTaskExecution>))]
public sealed class XAmzTargetUpdateTaskExecution : OpenStringEnum<XAmzTargetUpdateTaskExecution>
{
    private XAmzTargetUpdateTaskExecution(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateTaskExecution FmrsServiceUpdateTaskExecution = new(
        "FmrsService.UpdateTaskExecution");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceUpdateTaskExecution, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceUpdateTaskExecution => onFmrsServiceUpdateTaskExecution(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceUpdateTaskExecution, Action<string> otherwise)
    {
        if (this == FmrsServiceUpdateTaskExecution) onFmrsServiceUpdateTaskExecution();
        else otherwise(Value);
    }
}
