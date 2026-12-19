// Copyright (c) Pond Hawk Technologies Inc. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.Globalization;
using System.Linq.Expressions;
using System.Text.RegularExpressions;

namespace Pondhawk.Rules.Util;

/// <summary>
/// Builds member paths such as <c>Patch.Switches.Added[2].Pattern</c> from extractor expressions.
/// </summary>
internal static partial class MemberPath
{

    /// <summary>Gets the name of the last member an extractor reads, or an empty string if it does not end in a member.</summary>
    internal static string LastMember(LambdaExpression extractor)
    {
        return _StripConversions(extractor.Body) is MemberExpression member ? member.Member.Name : "";
    }


    /// <summary>Gets the full path an extractor reads from the fact, or an empty string if it is not a plain member path.</summary>
    internal static string FromExpression(LambdaExpression extractor)
    {
        var path = "";
        var current = _StripConversions(extractor.Body);

        while (current is not ParameterExpression)
        {
            Expression next;
            string segment;

            switch (current)
            {
                case MemberExpression { Expression: not null } member:
                    segment = member.Member.Name;
                    next = member.Expression;
                    break;

                case BinaryExpression { NodeType: ExpressionType.ArrayIndex, Right: ConstantExpression { Value: int index } } array:
                    segment = Index(index);
                    next = array.Left;
                    break;

                case MethodCallExpression { Object: not null, Method.Name: "get_Item", Arguments: [ConstantExpression { Value: int index }] } call:
                    segment = Index(index);
                    next = call.Object;
                    break;

                default:
                    return "";
            }

            path = Combine(segment, path);
            current = _StripConversions(next);
        }

        return path;
    }


    /// <summary>
    /// Gets the path from the source text of an extractor lambda, e.g. <c>x =&gt; x.Patch.Switches?.Added</c>.
    /// Returns <c>null</c> if the text is not a lambda over a plain member path.
    /// </summary>
    internal static string FromSource(string source)
    {
        if (string.IsNullOrWhiteSpace(source))
            return null;

        var match = _LambdaPattern().Match(source);
        if (!match.Success)
            return null;

        return _NoisePattern().Replace(match.Groups["path"].Value, "").TrimStart('.');
    }


    /// <summary>Joins two paths. An index segment is appended without a dot.</summary>
    internal static string Combine(string prefix, string path)
    {
        if (string.IsNullOrEmpty(prefix))
            return path ?? "";

        if (string.IsNullOrEmpty(path))
            return prefix;

        return path[0] == '[' ? prefix + path : $"{prefix}.{path}";
    }


    /// <summary>Formats a collection index segment.</summary>
    internal static string Index(int index) => string.Create(CultureInfo.InvariantCulture, $"[{index}]");


    private static Expression _StripConversions(Expression expression)
    {
        while (expression is UnaryExpression { NodeType: ExpressionType.Convert or ExpressionType.ConvertChecked or ExpressionType.TypeAs } unary)
            expression = unary.Operand;

        return expression;
    }


    // A one-parameter lambda whose body is only member access and constant indexes on that parameter,
    // with null-conditional (?.) and null-forgiving (!) operators allowed.
    [GeneratedRegex(@"^\s*(?:static\s+)?(?:(?<arg>@?\w+)|\((?:[^()]*\s)?\s*(?<arg>@?\w+)\s*\))\s*=>\s*\k<arg>\s*!?(?<path>(?:\s*\??\s*\.\s*@?[\p{L}_]\w*\s*!?|\s*\??\s*\[\s*\d+\s*\]\s*!?)+)\s*$", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex _LambdaPattern();

    [GeneratedRegex(@"[\s?!@]", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex _NoisePattern();

}
