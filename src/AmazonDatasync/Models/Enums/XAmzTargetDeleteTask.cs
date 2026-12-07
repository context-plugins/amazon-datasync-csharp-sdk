using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteTask>))]
public sealed class XAmzTargetDeleteTask : OpenStringEnum<XAmzTargetDeleteTask>
{
    private XAmzTargetDeleteTask(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteTask FmrsServiceDeleteTask = new("FmrsService.DeleteTask");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceDeleteTask, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceDeleteTask => onFmrsServiceDeleteTask(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceDeleteTask, Action<string> otherwise)
    {
        if (this == FmrsServiceDeleteTask) onFmrsServiceDeleteTask();
        else otherwise(Value);
    }
}
