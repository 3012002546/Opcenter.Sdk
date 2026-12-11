using Opcenter.Sdk.Librarys.PIInterop_OP.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class PIInterop_OPMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(InteroperabilityData)] = "dbo.InteroperabilityDa_1288211372",
        [typeof(InteroperabilityDataProperty)] = "dbo.InteroperabilityDat_867962300"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(InteroperabilityData), nameof(InteroperabilityData.Timestamp))] = true,
            [(typeof(InteroperabilityDataProperty), nameof(InteroperabilityDataProperty.PropertyType))] = true
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(InteroperabilityData), nameof(InteroperabilityData.Properties))] = ToChildren(
                nameof(InteroperabilityDataProperty.InteroperabilityData_Id),
                nameof(InteroperabilityDataProperty.InteroperabilityData_IsDeleted)),
            [(typeof(InteroperabilityDataProperty), nameof(InteroperabilityDataProperty.InteroperabilityData))] = ToParent(
                nameof(InteroperabilityDataProperty.InteroperabilityData_Id), nameof(InteroperabilityDataProperty.InteroperabilityData_IsDeleted))
        };
}
