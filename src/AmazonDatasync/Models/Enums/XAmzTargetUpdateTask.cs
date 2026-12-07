using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateTask>))]
public sealed class XAmzTargetUpdateTask : OpenStringEnum<XAmzTargetUpdateTask>
{
    private XAmzTargetUpdateTask(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateTask FmrsServiceUpdateTask = new("FmrsService.UpdateTask");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceUpdateTask, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceUpdateTask => onFmrsServiceUpdateTask(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceUpdateTask, Action<string> otherwise)
    {
        if (this == FmrsServiceUpdateTask) onFmrsServiceUpdateTask();
        else otherwise(Value);
    }
}
