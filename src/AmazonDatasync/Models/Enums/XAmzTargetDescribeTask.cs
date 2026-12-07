using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeTask>))]
public sealed class XAmzTargetDescribeTask : OpenStringEnum<XAmzTargetDescribeTask>
{
    private XAmzTargetDescribeTask(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeTask FmrsServiceDescribeTask = new("FmrsService.DescribeTask");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceDescribeTask, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceDescribeTask => onFmrsServiceDescribeTask(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceDescribeTask, Action<string> otherwise)
    {
        if (this == FmrsServiceDescribeTask) onFmrsServiceDescribeTask();
        else otherwise(Value);
    }
}
