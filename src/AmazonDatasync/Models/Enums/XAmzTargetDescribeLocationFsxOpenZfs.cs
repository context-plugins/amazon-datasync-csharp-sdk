using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeLocationFsxOpenZfs>))]
public sealed class XAmzTargetDescribeLocationFsxOpenZfs : OpenStringEnum<XAmzTargetDescribeLocationFsxOpenZfs>
{
    private XAmzTargetDescribeLocationFsxOpenZfs(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeLocationFsxOpenZfs FmrsServiceDescribeLocationFsxOpenZfs = new(
        "FmrsService.DescribeLocationFsxOpenZfs");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceDescribeLocationFsxOpenZfs,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceDescribeLocationFsxOpenZfs => onFmrsServiceDescribeLocationFsxOpenZfs(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceDescribeLocationFsxOpenZfs, Action<string> otherwise)
    {
        if (this == FmrsServiceDescribeLocationFsxOpenZfs) onFmrsServiceDescribeLocationFsxOpenZfs();
        else otherwise(Value);
    }
}
