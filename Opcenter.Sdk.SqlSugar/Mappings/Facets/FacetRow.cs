using System.Data;
using System.Globalization;
using Opcenter.Sdk.Librarys.UDM_RF.Reading;

namespace Opcenter.Sdk.SqlSugar;

/// <summary>
/// Reads the current extension row by physical column name during facet construction.
/// </summary>
public readonly struct FacetRow
{
    private readonly IDataRecord _record;

    internal FacetRow(IDataRecord record)
    {
        _record = record;
    }

    /// <summary>
    /// Reads a physical column. Use a nullable type for columns that allow database nulls.
    /// </summary>
    public T Get<T>(string column)
    {
        var value = _record[column];
        if (value is DBNull)
        {
            return default(T) is null ? default!
                : throw new InvalidOperationException($"Facet column '{column}' is null. Use a nullable type.");
        }

        if (value is T typed)
        {
            return typed;
        }

        var type = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);
        if (type.IsEnum)
        {
            return (T)Enum.ToObject(type, value);
        }

        if (type == typeof(Guid) && value is string id)
        {
            return (T)(object)Guid.Parse(id);
        }

        if (type == typeof(DateTimeOffset) && value is string timestamp)
        {
            return (T)(object)DateTimeOffset.Parse(timestamp, CultureInfo.InvariantCulture);
        }

        return (T)Convert.ChangeType(value, type, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Reads the unit and value columns of an OP quantity.
    /// </summary>
    public QuantityType? GetQuantity(string unitColumn, string valueColumn)
    {
        var unit = Get<string?>(unitColumn);
        var value = Get<decimal?>(valueColumn);
        return unit is null && value is null ? null : new QuantityType { UoMNId = unit, QuantityValue = value };
    }
}
