using Opcenter.Sdk.Librarys.ProductionHistory_MS.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class ProductionHistory_MSMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(ContextAliasAssociationWithEntity)] = "dbo.ContextAliasAssociat_92590254"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(ContextAliasAssociationWithEntity), nameof(ContextAliasAssociationWithEntity.ContextFieldNId))] = true
        };
}
