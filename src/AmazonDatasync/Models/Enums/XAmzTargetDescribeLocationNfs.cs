using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeLocationNfs>))]
public sealed class XAmzTargetDescribeLocationNfs : OpenStringEnum<XAmzTargetDescribeLocationNfs>
{
    private XAmzTargetDescribeLocationNfs(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeLocationNfs FmrsServiceDescribeLocationNfs = new(
        "FmrsService.DescribeLocationNfs");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceDescribeLocationNfs, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceDescribeLocationNfs => onFmrsServiceDescribeLocationNfs(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceDescribeLocationNfs, Action<string> otherwise)
    {
        if (this == FmrsServiceDescribeLocationNfs) onFmrsServiceDescribeLocationNfs();
        else otherwise(Value);
    }
}
