using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeLocationFsxWindows>))]
public sealed class XAmzTargetDescribeLocationFsxWindows : OpenStringEnum<XAmzTargetDescribeLocationFsxWindows>
{
    private XAmzTargetDescribeLocationFsxWindows(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeLocationFsxWindows FmrsServiceDescribeLocationFsxWindows = new(
        "FmrsService.DescribeLocationFsxWindows");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceDescribeLocationFsxWindows,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceDescribeLocationFsxWindows => onFmrsServiceDescribeLocationFsxWindows(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceDescribeLocationFsxWindows, Action<string> otherwise)
    {
        if (this == FmrsServiceDescribeLocationFsxWindows) onFmrsServiceDescribeLocationFsxWindows();
        else otherwise(Value);
    }
}
