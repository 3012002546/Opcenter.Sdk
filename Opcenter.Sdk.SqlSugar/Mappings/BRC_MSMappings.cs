using Opcenter.Sdk.Librarys.BRC_MS.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class BRC_MSMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(BarcodeItemType)] = "dbo.BarcodeItemType_Si_1766152608",
        [typeof(BarcodeRule)] = "dbo.BarcodeRule_Siemens_799252857",
        [typeof(BarcodeRulePart)] = "dbo.BarcodeRulePart_Siem_78707491"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(BarcodeItemType), nameof(BarcodeItemType.NId))] = true
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(BarcodeRule), nameof(BarcodeRule.BarcodeRulePart))] = ToChildren(
                nameof(BarcodeRulePart.BarcodeRule_Id), nameof(BarcodeRulePart.BarcodeRule_IsDeleted)),
            [(typeof(BarcodeRulePart), nameof(BarcodeRulePart.BarcodeRule))] = ToParent(
                nameof(BarcodeRulePart.BarcodeRule_Id), nameof(BarcodeRulePart.BarcodeRule_IsDeleted))
        };
}
