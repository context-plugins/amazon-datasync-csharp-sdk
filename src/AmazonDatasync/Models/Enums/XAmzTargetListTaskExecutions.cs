using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTaskExecutions>))]
public sealed class XAmzTargetListTaskExecutions : OpenStringEnum<XAmzTargetListTaskExecutions>
{
    private XAmzTargetListTaskExecutions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTaskExecutions FmrsServiceListTaskExecutions = new(
        "FmrsService.ListTaskExecutions");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceListTaskExecutions, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceListTaskExecutions => onFmrsServiceListTaskExecutions(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceListTaskExecutions, Action<string> otherwise)
    {
        if (this == FmrsServiceListTaskExecutions) onFmrsServiceListTaskExecutions();
        else otherwise(Value);
    }
}
