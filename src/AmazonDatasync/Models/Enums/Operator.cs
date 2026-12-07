using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// The operator that is used to compare filter values (for example, Equals or Contains).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Operator>))]
public sealed class Operator : OpenStringEnum<Operator>
{
    private Operator(string value) : base(value)
    {
    }

    public static readonly Operator EqualsMember = new("Equals");

    public static readonly Operator NotEquals = new("NotEquals");

    public static readonly Operator In = new("In");

    public static readonly Operator LessThanOrEqual = new("LessThanOrEqual");

    public static readonly Operator LessThan = new("LessThan");

    public static readonly Operator GreaterThanOrEqual = new("GreaterThanOrEqual");

    public static readonly Operator GreaterThan = new("GreaterThan");

    public static readonly Operator Contains = new("Contains");

    public static readonly Operator NotContains = new("NotContains");

    public static readonly Operator BeginsWith = new("BeginsWith");

    public TResult Match<TResult>(Func<TResult> onEqualsMember,
        Func<TResult> onNotEquals,
        Func<TResult> onIn,
        Func<TResult> onLessThanOrEqual,
        Func<TResult> onLessThan,
        Func<TResult> onGreaterThanOrEqual,
        Func<TResult> onGreaterThan,
        Func<TResult> onContains,
        Func<TResult> onNotContains,
        Func<TResult> onBeginsWith,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EqualsMember => onEqualsMember(),
            _ when this == NotEquals => onNotEquals(),
            _ when this == In => onIn(),
            _ when this == LessThanOrEqual => onLessThanOrEqual(),
            _ when this == LessThan => onLessThan(),
            _ when this == GreaterThanOrEqual => onGreaterThanOrEqual(),
            _ when this == GreaterThan => onGreaterThan(),
            _ when this == Contains => onContains(),
            _ when this == NotContains => onNotContains(),
            _ when this == BeginsWith => onBeginsWith(),
            _ => otherwise(Value)
        };

    public void Match(Action onEqualsMember,
        Action onNotEquals,
        Action onIn,
        Action onLessThanOrEqual,
        Action onLessThan,
        Action onGreaterThanOrEqual,
        Action onGreaterThan,
        Action onContains,
        Action onNotContains,
        Action onBeginsWith,
        Action<string> otherwise)
    {
        if (this == EqualsMember) onEqualsMember();
        else if (this == NotEquals) onNotEquals();
        else if (this == In) onIn();
        else if (this == LessThanOrEqual) onLessThanOrEqual();
        else if (this == LessThan) onLessThan();
        else if (this == GreaterThanOrEqual) onGreaterThanOrEqual();
        else if (this == GreaterThan) onGreaterThan();
        else if (this == Contains) onContains();
        else if (this == NotContains) onNotContains();
        else if (this == BeginsWith) onBeginsWith();
        else otherwise(Value);
    }
}
