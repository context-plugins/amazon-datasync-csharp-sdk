using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTagsForResource>))]
public sealed class XAmzTargetListTagsForResource : OpenStringEnum<XAmzTargetListTagsForResource>
{
    private XAmzTargetListTagsForResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTagsForResource FmrsServiceListTagsForResource = new(
        "FmrsService.ListTagsForResource");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceListTagsForResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceListTagsForResource => onFmrsServiceListTagsForResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceListTagsForResource, Action<string> otherwise)
    {
        if (this == FmrsServiceListTagsForResource) onFmrsServiceListTagsForResource();
        else otherwise(Value);
    }
}
