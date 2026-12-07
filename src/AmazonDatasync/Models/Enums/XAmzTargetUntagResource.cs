using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUntagResource>))]
public sealed class XAmzTargetUntagResource : OpenStringEnum<XAmzTargetUntagResource>
{
    private XAmzTargetUntagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUntagResource FmrsServiceUntagResource = new("FmrsService.UntagResource");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceUntagResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceUntagResource => onFmrsServiceUntagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceUntagResource, Action<string> otherwise)
    {
        if (this == FmrsServiceUntagResource) onFmrsServiceUntagResource();
        else otherwise(Value);
    }
}
