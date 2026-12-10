using Opcenter.Sdk.Librarys.BRC_OP.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class BRC_OPMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(BarcodeHistory)] = "dbo.BarcodeHistory_Sie_1415046724",
        [typeof(ValidationCheckHistory)] = "dbo.ValidationCheckHis_1382938194"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(BarcodeHistory), nameof(BarcodeHistory.Timestamp))] = true,
            [(typeof(ValidationCheckHistory), nameof(ValidationCheckHistory.IsValid))] = true
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(BarcodeHistory), nameof(BarcodeHistory.ValidationCheckHistory))] = ToChildren(
                nameof(ValidationCheckHistory.BarcodeHistory_Id), nameof(ValidationCheckHistory.BarcodeHistory_IsDeleted)),
            [(typeof(ValidationCheckHistory), nameof(ValidationCheckHistory.BarcodeHistory))] = ToParent(
                nameof(ValidationCheckHistory.BarcodeHistory_Id), nameof(ValidationCheckHistory.BarcodeHistory_IsDeleted))
        };
}
