using global::SqlSugar;

namespace Opcenter.Sdk.SqlSugar.Mappings;

/// <summary>
/// Applies the verified EXPR system column conventions to standard entities.
/// </summary>
internal abstract class StandardEntityMappings : OpcenterEntityMappings
{
    protected override IReadOnlyDictionary<string, Action<EntityColumnInfo>> ColumnOverrides { get; } =
        new Dictionary<string, Action<EntityColumnInfo>>
        {
            [nameof(Entity.ConcurrencyToken)] = column => column.IsIgnore = true,
            [nameof(Entity.OptimisticVersion)] = column =>
            {
                column.IsNullable = false;
                column.IsOnlyIgnoreInsert = true;
                column.IsOnlyIgnoreUpdate = true;
            }
        };
}
