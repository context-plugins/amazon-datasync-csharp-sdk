using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeAgent>))]
public sealed class XAmzTargetDescribeAgent : OpenStringEnum<XAmzTargetDescribeAgent>
{
    private XAmzTargetDescribeAgent(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeAgent FmrsServiceDescribeAgent = new("FmrsService.DescribeAgent");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceDescribeAgent, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceDescribeAgent => onFmrsServiceDescribeAgent(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceDescribeAgent, Action<string> otherwise)
    {
        if (this == FmrsServiceDescribeAgent) onFmrsServiceDescribeAgent();
        else otherwise(Value);
    }
}
