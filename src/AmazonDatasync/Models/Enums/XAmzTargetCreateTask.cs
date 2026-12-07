using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateTask>))]
public sealed class XAmzTargetCreateTask : OpenStringEnum<XAmzTargetCreateTask>
{
    private XAmzTargetCreateTask(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateTask FmrsServiceCreateTask = new("FmrsService.CreateTask");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceCreateTask, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceCreateTask => onFmrsServiceCreateTask(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceCreateTask, Action<string> otherwise)
    {
        if (this == FmrsServiceCreateTask) onFmrsServiceCreateTask();
        else otherwise(Value);
    }
}
