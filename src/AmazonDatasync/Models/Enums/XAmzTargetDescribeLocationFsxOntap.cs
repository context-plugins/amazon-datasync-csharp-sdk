using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeLocationFsxOntap>))]
public sealed class XAmzTargetDescribeLocationFsxOntap : OpenStringEnum<XAmzTargetDescribeLocationFsxOntap>
{
    private XAmzTargetDescribeLocationFsxOntap(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeLocationFsxOntap FmrsServiceDescribeLocationFsxOntap = new(
        "FmrsService.DescribeLocationFsxOntap");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceDescribeLocationFsxOntap,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceDescribeLocationFsxOntap => onFmrsServiceDescribeLocationFsxOntap(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceDescribeLocationFsxOntap, Action<string> otherwise)
    {
        if (this == FmrsServiceDescribeLocationFsxOntap) onFmrsServiceDescribeLocationFsxOntap();
        else otherwise(Value);
    }
}
