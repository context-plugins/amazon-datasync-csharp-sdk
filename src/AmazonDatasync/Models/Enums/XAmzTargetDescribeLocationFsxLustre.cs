using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeLocationFsxLustre>))]
public sealed class XAmzTargetDescribeLocationFsxLustre : OpenStringEnum<XAmzTargetDescribeLocationFsxLustre>
{
    private XAmzTargetDescribeLocationFsxLustre(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeLocationFsxLustre FmrsServiceDescribeLocationFsxLustre = new(
        "FmrsService.DescribeLocationFsxLustre");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceDescribeLocationFsxLustre,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceDescribeLocationFsxLustre => onFmrsServiceDescribeLocationFsxLustre(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceDescribeLocationFsxLustre, Action<string> otherwise)
    {
        if (this == FmrsServiceDescribeLocationFsxLustre) onFmrsServiceDescribeLocationFsxLustre();
        else otherwise(Value);
    }
}
