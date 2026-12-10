using System.Diagnostics.CodeAnalysis;
using Opcenter.Sdk.Librarys.UDM_RF.Reading;

namespace Opcenter.Sdk.SqlSugar.Mappings.ValueObjects;

/// <summary>
/// Stores the physical column names shared by Opcenter value object mappings.
/// </summary>
internal static class OwnedColumnNames
{
    // EXPR, 对照表.xlsx, Sheet3: each value object uses two columns on the entity's table.
    private static readonly IReadOnlyDictionary<(Type ValueType, string Property), string> Columns =
        new Dictionary<(Type, string), string>
        {
            [(typeof(StatusType), nameof(StatusType.StateMachineNId))] = "StateMachineNId.Status",
            [(typeof(StatusType), nameof(StatusType.StatusNId))] = "StatusNId.Status",
            [(typeof(QuantityType), nameof(QuantityType.UoMNId))] = "UoMNId.Quantity",
            [(typeof(QuantityType), nameof(QuantityType.QuantityValue))] = "QuantityValue.Quantity"
        };

    internal static bool TryGetValue(Type valueType, string propertyName, [NotNullWhen(true)] out string? columnName)
    {
        return Columns.TryGetValue((valueType, propertyName), out columnName);
    }
}
