using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeLocationSmb>))]
public sealed class XAmzTargetDescribeLocationSmb : OpenStringEnum<XAmzTargetDescribeLocationSmb>
{
    private XAmzTargetDescribeLocationSmb(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeLocationSmb FmrsServiceDescribeLocationSmb = new(
        "FmrsService.DescribeLocationSmb");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceDescribeLocationSmb, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceDescribeLocationSmb => onFmrsServiceDescribeLocationSmb(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceDescribeLocationSmb, Action<string> otherwise)
    {
        if (this == FmrsServiceDescribeLocationSmb) onFmrsServiceDescribeLocationSmb();
        else otherwise(Value);
    }
}
