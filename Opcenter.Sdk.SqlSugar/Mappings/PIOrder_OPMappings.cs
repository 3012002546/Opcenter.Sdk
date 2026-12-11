using Opcenter.Sdk.Librarys.PIOrder_OP.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class PIOrder_OPMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(Order)] = "dbo.Order_Siemens_Simati_69827994",
        [typeof(OrderOperationEquipmentRequirement)] = "dbo.OrderOperationEqui_1003603520",
        [typeof(OrderOperationMaterialRequirement)] = "dbo.OrderOperationMater_417492286",
        [typeof(OrderOperationParameterRequirement)] = "dbo.OrderOperationPara_1075375672",
        [typeof(OrderUserField)] = "dbo.OrderUserField_Sie_1568720380"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(Order), nameof(Order.NId))] = true,
            [(typeof(OrderUserField), nameof(OrderUserField.NId))] = true
        };

    protected override IReadOnlySet<(Type Entity, string Property)> OwnedProperties { get; } =
        new HashSet<(Type, string)>
        {
            (typeof(Order), nameof(Order.Quantity)),
            (typeof(Order), nameof(Order.Status)),
            (typeof(OrderOperationMaterialRequirement), nameof(OrderOperationMaterialRequirement.Quantity))
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(Order), nameof(Order.UserFields))] = ToChildren(
                nameof(OrderUserField.Order_Id),
                nameof(OrderUserField.Order_IsDeleted)),
            [(typeof(OrderUserField), nameof(OrderUserField.Order))] = ToParent(
                nameof(OrderUserField.Order_Id), nameof(OrderUserField.Order_IsDeleted))
        };
}
