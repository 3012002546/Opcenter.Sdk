using System.Collections;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using System.Text.Json.Serialization;

namespace Opcenter.Sdk;

internal static class ODataFilter
{
    internal static string Translate(Expression expression, ParameterExpression entity)
    {
        return expression switch
        {
            BinaryExpression binary => TranslateBinary(binary, entity),
            UnaryExpression { NodeType: ExpressionType.Not, Method: null } unary =>
                $"not ({Translate(unary.Operand, entity)})",
            UnaryExpression { NodeType: ExpressionType.Convert, Method: null } unary
                when Nullable.GetUnderlyingType(unary.Type) == unary.Operand.Type => Translate(unary.Operand, entity),
            // The compiler inserts decimal.op_Implicit for integer literals in quantity comparisons.
            UnaryExpression { NodeType: ExpressionType.Convert, Method.Name: "op_Implicit" } unary
                when unary.Method.DeclaringType == typeof(decimal) && unary.Type == typeof(decimal)
                => Translate(unary.Operand, entity),
            MethodCallExpression call => TranslateMethod(call, entity),
            MemberExpression member => TranslateMember(member, entity),
            ConstantExpression constant => FormatLiteral(constant.Value),
            _ => throw Unsupported(expression)
        };
    }

    private static string StringLiteral(string value)
    {
        return $"'{value.Replace("'", "''")}'";
    }

    private static string TranslateBinary(BinaryExpression expression, ParameterExpression entity)
    {
        var operation = expression.NodeType switch
        {
            ExpressionType.Equal => "eq",
            ExpressionType.NotEqual => "ne",
            ExpressionType.GreaterThan => "gt",
            ExpressionType.GreaterThanOrEqual => "ge",
            ExpressionType.LessThan => "lt",
            ExpressionType.LessThanOrEqual => "le",
            ExpressionType.AndAlso => "and",
            ExpressionType.OrElse => "or",
            _ => throw Unsupported(expression)
        };

        var logical = expression.NodeType is ExpressionType.AndAlso or ExpressionType.OrElse;
        string Operand(Expression operand)
        {
            // A lifted comparison can hide the nested binary behind a conversion to bool?.
            if (operand is UnaryExpression { NodeType: ExpressionType.Convert, Method: null } conversion
                && Nullable.GetUnderlyingType(conversion.Type) == conversion.Operand.Type)
            {
                operand = conversion.Operand;
            }

            var text = Translate(operand, entity);
            return !logical && operand is BinaryExpression { NodeType: not (ExpressionType.AndAlso or ExpressionType.OrElse) }
                ? $"({text})" : text;
        }

        var left = Operand(expression.Left);
        var right = Operand(expression.Right);
        var comparison = $"{left} {operation} {right}";
        return logical ? $"({comparison})" : comparison;
    }

    private static string TranslateMethod(MethodCallExpression call, ParameterExpression entity)
    {
        if (call.Method.DeclaringType == typeof(string))
        {
            return TranslateStringMethod(call, entity);
        }

        if (call.Method.DeclaringType == typeof(Enumerable) && call.Method.Name == nameof(Enumerable.Contains)
            && call.Arguments.Count == 2)
        {
            return TranslateMembership(call.Arguments[0], call.Arguments[1], entity);
        }

        if (call.Object is not null && call.Method.DeclaringType is { IsGenericType: true } listType
            && listType.GetGenericTypeDefinition() == typeof(List<>) && call.Method.Name == nameof(List<int>.Contains))
        {
            return TranslateMembership(call.Object, call.Arguments[0], entity);
        }

        throw Unsupported(call);
    }

    private static string TranslateStringMethod(MethodCallExpression call, ParameterExpression entity)
    {
        if (call.Object is null)
        {
            if (call.Method.Name == nameof(string.Equals) && call.Arguments.Count == 2)
            {
                return $"({Translate(call.Arguments[0], entity)} eq {Translate(call.Arguments[1], entity)})";
            }

            if (call.Method.Name is nameof(string.IsNullOrEmpty) or nameof(string.IsNullOrWhiteSpace))
            {
                var value = Translate(call.Arguments[0], entity);
                var text = call.Method.Name == nameof(string.IsNullOrWhiteSpace) ? $"trim({value})" : value;
                return $"({value} eq null or {text} eq '')";
            }

            throw Unsupported(call);
        }

        var function = (call.Method.Name, call.Arguments.Count) switch
        {
            (nameof(string.Contains), 1) when call.Arguments[0].Type == typeof(string) => "contains",
            (nameof(string.StartsWith), 1) when call.Arguments[0].Type == typeof(string) => "startswith",
            (nameof(string.EndsWith), 1) when call.Arguments[0].Type == typeof(string) => "endswith",
            (nameof(string.IndexOf), 1) when call.Arguments[0].Type == typeof(string) => "indexof",
            (nameof(string.ToLower), 0) or (nameof(string.ToLowerInvariant), 0) => "tolower",
            (nameof(string.ToUpper), 0) or (nameof(string.ToUpperInvariant), 0) => "toupper",
            (nameof(string.Trim), 0) => "trim",
            (nameof(string.Substring), 1 or 2) => "substring",
            (nameof(string.Equals), 1) when call.Arguments[0].Type == typeof(string) => null,
            _ => throw Unsupported(call)
        };

        var instance = Translate(call.Object, entity);
        return function is null
            ? $"({instance} eq {Translate(call.Arguments[0], entity)})"
            : $"{function}({string.Join(",", call.Arguments.Select(argument => Translate(argument, entity)).Prepend(instance))})";
    }

    private static string TranslateMembership(Expression source, Expression item, ParameterExpression entity)
    {
        var property = Translate(item, entity);
        var literals = ReadList(source).Select(FormatLiteral).Distinct(StringComparer.Ordinal).ToArray();
        return literals.Length == 0 ? "false" : $"({string.Join(" or ", literals.Select(value => $"{property} eq {value}"))})";
    }

    private static IEnumerable<object?> ReadList(Expression source)
    {
        if (source is NewArrayExpression { NodeType: ExpressionType.NewArrayInit } array)
        {
            return array.Expressions.Select(ReadValue);
        }

        if (ReadValue(source) is IList values && (values.GetType().IsArray ||
            values.GetType() is { IsGenericType: true } listType && listType.GetGenericTypeDefinition() == typeof(List<>)))
        {
            return values.Cast<object?>();
        }

        throw Unsupported(source);
    }

    private static string TranslateMember(MemberExpression member, ParameterExpression entity)
    {
        if (member.Expression is { } instance)
        {
            if (Nullable.GetUnderlyingType(instance.Type) is not null)
            {
                return member.Member.Name == nameof(Nullable<int>.HasValue)
                    ? $"({Translate(instance, entity)} ne null)"
                    : Translate(instance, entity);
            }

            if (GetMemberFunction(member) is { } function)
            {
                return $"{function}({Translate(instance, entity)})";
            }
        }

        return GetPropertyPath(member, entity) ?? FormatLiteral(ReadValue(member));
    }

    private static string? GetMemberFunction(MemberExpression member)
    {
        if (member.Expression?.Type == typeof(string) && member.Member.Name == nameof(string.Length))
        {
            return "length";
        }

        return member.Expression?.Type == typeof(DateTimeOffset) && member.Member.Name is nameof(DateTimeOffset.Year)
            or nameof(DateTimeOffset.Month) or nameof(DateTimeOffset.Day) or nameof(DateTimeOffset.Hour)
            or nameof(DateTimeOffset.Minute) or nameof(DateTimeOffset.Second)
            ? member.Member.Name.ToLowerInvariant() : null;
    }

    internal static string GetSortKey(Expression expression, ParameterExpression entity)
    {
        if (expression is MemberExpression member)
        {
            if (GetMemberFunction(member) is { } function && member.Expression is MemberExpression source
                && GetPropertyPath(source, entity) is { } argument)
            {
                return $"{function}({argument})";
            }

            if (GetPropertyPath(member, entity) is { } path)
            {
                return path;
            }
        }

        throw new NotSupportedException($"'{expression}' does not select a supported OData sort key.");
    }

    internal static string? GetPropertyPath(MemberExpression member, ParameterExpression entity)
    {
        if (member.Member is not PropertyInfo property || member.Expression is null)
        {
            return null;
        }

        var name = property.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name ?? property.Name;
        if (member.Expression == entity)
        {
            return name;
        }

        var parent = member.Expression is MemberExpression parentMember ? GetPropertyPath(parentMember, entity) : null;
        if (parent is null)
        {
            return null;
        }

        var owner = member.Expression.Type;
        if (Nullable.GetUnderlyingType(owner) is not null && property.Name == nameof(Nullable<int>.Value))
        {
            return parent;
        }

        // CLR members of scalar values and collections are not OData path segments.
        if (owner.IsValueType || typeof(IEnumerable).IsAssignableFrom(owner))
        {
            throw new NotSupportedException($"'{member}' is not an OData property path.");
        }

        return $"{parent}/{name}";
    }

    private static object? ReadValue(Expression? expression)
    {
        return expression switch
        {
            null => null,
            ConstantExpression constant => constant.Value,
            UnaryExpression { NodeType: ExpressionType.Convert, Method: null } unary
                when Nullable.GetUnderlyingType(unary.Type) == unary.Operand.Type => ReadValue(unary.Operand),
            MemberExpression { Member: FieldInfo field } member => field.GetValue(ReadValue(member.Expression)),
            MemberExpression { Member: PropertyInfo property } member => property.GetValue(ReadValue(member.Expression)),
            _ => throw Unsupported(expression)
        };
    }

    private static string FormatLiteral(object? value)
    {
        return value switch
        {
            null => "null",
            string text => StringLiteral(text),
            bool flag => flag ? "true" : "false",
            Guid id => id.ToString("D"),
            DateTimeOffset timestamp => timestamp.ToString("O", CultureInfo.InvariantCulture),
            byte or sbyte or short or ushort or int or uint or long or ulong or decimal =>
                Convert.ToString(value, CultureInfo.InvariantCulture)!,
            float number when !float.IsNaN(number) && !float.IsInfinity(number) => number.ToString("R", CultureInfo.InvariantCulture),
            double number when !double.IsNaN(number) && !double.IsInfinity(number) => number.ToString("R", CultureInfo.InvariantCulture),
            _ => throw new NotSupportedException($"OData filters do not support values of type {value.GetType().Name}.")
        };
    }

    private static NotSupportedException Unsupported(Expression expression)
    {
        return new NotSupportedException($"The expression '{expression}' cannot be translated to an OData filter.");
    }
}
