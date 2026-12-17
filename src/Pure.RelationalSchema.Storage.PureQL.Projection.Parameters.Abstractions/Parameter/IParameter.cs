using Pure.Primitives.Abstractions.String;
using Pure.RelationalSchema.Storage.PureQL.Projection.Parameters.Abstractions.ParameterType;

namespace Pure.RelationalSchema.Storage.PureQL.Projection.Parameters.Abstractions.Parameter;

/// <summary>
/// The value bound to a query parameter of
/// <c>Pure.RelationalSchema.Storage.PureQL.Projection</c>: the counterpart of a PureQL
/// literal (<c>PureQL.CSharp.Model.Literals.ILiteral</c>, from <c>LiteralInteger</c> to
/// <c>LiteralUuidNullable</c>), with its value held as the text a stored cell holds.
/// </summary>
public interface IParameter
{
    /// <summary>
    /// The PureQL type of the bound value; a nullable type marks a typed null.
    /// </summary>
    public IParameterType Type { get; }

    /// <summary>
    /// The bound value as invariant cell text, in the format the projection writes and
    /// parses stored cells: an integer such as <c>-42</c>; an exact decimal without an
    /// exponent or trailing zeros in the fraction, such as <c>1.5</c>; the string itself;
    /// <c>True</c> or <c>False</c>; a <c>yyyy-MM-dd</c> date; a <c>HH:mm:ss</c> time; a
    /// <c>yyyy-MM-ddTHH:mm:ss</c> datetime in UTC, without an offset; a lower case
    /// <c>D</c>-format uuid. Times and datetimes carry fractional seconds, up to seven
    /// digits, only when present. A typed null is the empty string. A list parameter,
    /// <see cref="ListParameter.IListParameter"/>, holds a JSON array of its items'
    /// values instead.
    /// <para>
    /// The value of a non-null <c>date</c>, <c>time</c> or <c>datetime</c> parameter may
    /// instead be date math, relative to the UTC instant a query runs, which the
    /// projection evaluates again each time it runs: <c>now</c>, then any number of
    /// parts, each a sign (<c>+</c> or <c>-</c>), an amount of digits (at most
    /// 2147483647) and a unit, such as <c>now-10d</c> or <c>now-1M-5d</c>. The units are
    /// <c>y</c> (years), <c>M</c> (months), <c>d</c> (days), <c>h</c> (hours), <c>m</c>
    /// (minutes) and <c>s</c> (seconds), each at most once, in that order, and all parts
    /// have the same sign. A date takes <c>y</c>, <c>M</c> and <c>d</c>, a time
    /// <c>h</c>, <c>m</c> and <c>s</c>, a datetime all six. Years and months are added as
    /// calendar months, the day clamped to the end of a shorter month, then the days,
    /// hours, minutes and seconds; a time wraps around midnight. Text that starts with
    /// <c>now</c> and does not follow this grammar fails the query. The items of a list
    /// parameter are never date math.
    /// </para>
    /// </summary>
    public IString Value { get; }
}
