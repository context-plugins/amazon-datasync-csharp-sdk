using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeLocationAzureBlob>))]
public sealed class XAmzTargetDescribeLocationAzureBlob : OpenStringEnum<XAmzTargetDescribeLocationAzureBlob>
{
    private XAmzTargetDescribeLocationAzureBlob(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeLocationAzureBlob FmrsServiceDescribeLocationAzureBlob = new(
        "FmrsService.DescribeLocationAzureBlob");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceDescribeLocationAzureBlob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceDescribeLocationAzureBlob => onFmrsServiceDescribeLocationAzureBlob(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceDescribeLocationAzureBlob, Action<string> otherwise)
    {
        if (this == FmrsServiceDescribeLocationAzureBlob) onFmrsServiceDescribeLocationAzureBlob();
        else otherwise(Value);
    }
}
