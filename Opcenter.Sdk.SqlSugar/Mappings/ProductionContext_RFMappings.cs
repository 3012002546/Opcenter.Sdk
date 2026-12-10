using Opcenter.Sdk.Librarys.ProductionContext_RF.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class ProductionContext_RFMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(ProductionContext)] = "dbo.ProductionContext_S_878207694",
        [typeof(ProductionContextField)] = "dbo.ProductionContextFi_929441558"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(ProductionContext), nameof(ProductionContext.Application))] = true,
            [(typeof(ProductionContext), nameof(ProductionContext.Element))] = true,
            [(typeof(ProductionContext), nameof(ProductionContext.Module))] = true,
            [(typeof(ProductionContext), nameof(ProductionContext.Screen))] = true,
            [(typeof(ProductionContext), nameof(ProductionContext.UserName))] = true,
            [(typeof(ProductionContextField), nameof(ProductionContextField.NId))] = true
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(ProductionContextField), nameof(ProductionContextField.ProductionContext))] = ToParent(
                nameof(ProductionContextField.ProductionContext_Id), nameof(ProductionContextField.ProductionContext_IsDeleted))
        };
}
