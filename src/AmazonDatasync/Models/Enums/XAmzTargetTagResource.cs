using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTagResource>))]
public sealed class XAmzTargetTagResource : OpenStringEnum<XAmzTargetTagResource>
{
    private XAmzTargetTagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTagResource FmrsServiceTagResource = new("FmrsService.TagResource");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceTagResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceTagResource => onFmrsServiceTagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceTagResource, Action<string> otherwise)
    {
        if (this == FmrsServiceTagResource) onFmrsServiceTagResource();
        else otherwise(Value);
    }
}
