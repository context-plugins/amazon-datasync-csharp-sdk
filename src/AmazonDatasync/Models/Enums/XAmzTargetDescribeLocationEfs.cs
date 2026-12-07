using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeLocationEfs>))]
public sealed class XAmzTargetDescribeLocationEfs : OpenStringEnum<XAmzTargetDescribeLocationEfs>
{
    private XAmzTargetDescribeLocationEfs(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeLocationEfs FmrsServiceDescribeLocationEfs = new(
        "FmrsService.DescribeLocationEfs");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceDescribeLocationEfs, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceDescribeLocationEfs => onFmrsServiceDescribeLocationEfs(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceDescribeLocationEfs, Action<string> otherwise)
    {
        if (this == FmrsServiceDescribeLocationEfs) onFmrsServiceDescribeLocationEfs();
        else otherwise(Value);
    }
}
