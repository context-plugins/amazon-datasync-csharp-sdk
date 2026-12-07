using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeLocationHdfs>))]
public sealed class XAmzTargetDescribeLocationHdfs : OpenStringEnum<XAmzTargetDescribeLocationHdfs>
{
    private XAmzTargetDescribeLocationHdfs(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeLocationHdfs FmrsServiceDescribeLocationHdfs = new(
        "FmrsService.DescribeLocationHdfs");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceDescribeLocationHdfs, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceDescribeLocationHdfs => onFmrsServiceDescribeLocationHdfs(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceDescribeLocationHdfs, Action<string> otherwise)
    {
        if (this == FmrsServiceDescribeLocationHdfs) onFmrsServiceDescribeLocationHdfs();
        else otherwise(Value);
    }
}
