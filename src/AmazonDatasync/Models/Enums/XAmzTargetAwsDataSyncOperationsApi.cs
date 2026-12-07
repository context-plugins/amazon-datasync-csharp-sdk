using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsDataSyncOperationsApi>))]
public sealed class XAmzTargetAwsDataSyncOperationsApi : OpenStringEnum<XAmzTargetAwsDataSyncOperationsApi>
{
    private XAmzTargetAwsDataSyncOperationsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsDataSyncOperationsApi FmrsServiceDescribeLocationS3 = new(
        "FmrsService.DescribeLocationS3");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceDescribeLocationS3, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceDescribeLocationS3 => onFmrsServiceDescribeLocationS3(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceDescribeLocationS3, Action<string> otherwise)
    {
        if (this == FmrsServiceDescribeLocationS3) onFmrsServiceDescribeLocationS3();
        else otherwise(Value);
    }
}
