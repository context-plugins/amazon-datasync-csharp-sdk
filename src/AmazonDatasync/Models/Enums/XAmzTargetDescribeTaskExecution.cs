using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeTaskExecution>))]
public sealed class XAmzTargetDescribeTaskExecution : OpenStringEnum<XAmzTargetDescribeTaskExecution>
{
    private XAmzTargetDescribeTaskExecution(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeTaskExecution FmrsServiceDescribeTaskExecution = new(
        "FmrsService.DescribeTaskExecution");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceDescribeTaskExecution, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceDescribeTaskExecution => onFmrsServiceDescribeTaskExecution(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceDescribeTaskExecution, Action<string> otherwise)
    {
        if (this == FmrsServiceDescribeTaskExecution) onFmrsServiceDescribeTaskExecution();
        else otherwise(Value);
    }
}
