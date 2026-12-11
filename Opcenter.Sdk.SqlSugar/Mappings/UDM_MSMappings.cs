using Opcenter.Sdk.Librarys.UDM_MS.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class UDM_MSMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(BillOfMaterials)] = "dbo.BillOfMaterials_Si_1599946022",
        [typeof(BillOfMaterialsItem)] = "dbo.BillOfMaterialsItem_740980688",
        [typeof(BillOfMaterialsTemplate)] = "dbo.MasterDataTemplate_1180080737",
        [typeof(BillOfMaterialsUserField)] = "dbo.BillOfMaterialsUser_530003866",
        [typeof(MasterDataTemplateUserField)] = "dbo.MasterDataTemplate_1127642263",
        [typeof(Operation)] = "dbo.Operation_Siemens__1738138217",
        [typeof(OperationUserField)] = "dbo.OperationUserField_1786799055",
        [typeof(MasterDataTemplate)] = "dbo.MasterDataTemplate_1180080737"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(BillOfMaterials), nameof(BillOfMaterials.IsCurrent))] = true,
            [(typeof(BillOfMaterials), nameof(BillOfMaterials.NId))] = true,
            [(typeof(BillOfMaterialsItem), nameof(BillOfMaterialsItem.NId))] = true,
            [(typeof(BillOfMaterialsItem), nameof(BillOfMaterialsItem.Sequence))] = true,
            [(typeof(BillOfMaterialsItem), nameof(BillOfMaterialsItem.UseBillOfMaterials))] = true,
            [(typeof(BillOfMaterialsUserField), nameof(BillOfMaterialsUserField.NId))] = true,
            [(typeof(BillOfMaterialsUserField), nameof(BillOfMaterialsUserField.UserFieldType))] = true,
            [(typeof(MasterDataTemplateUserField), nameof(MasterDataTemplateUserField.NId))] = true,
            [(typeof(MasterDataTemplateUserField), nameof(MasterDataTemplateUserField.UserFieldType))] = true,
            [(typeof(Operation), nameof(Operation.IsCurrent))] = true,
            [(typeof(Operation), nameof(Operation.NId))] = true,
            [(typeof(OperationUserField), nameof(OperationUserField.NId))] = true,
            [(typeof(OperationUserField), nameof(OperationUserField.UserFieldType))] = true,
            [(typeof(MasterDataTemplate), nameof(MasterDataTemplate.NId))] = true,
            [(typeof(BillOfMaterialsTemplate), nameof(BillOfMaterialsTemplate.NId))] = true
        };

    protected override IReadOnlySet<(Type Entity, string Property)> OwnedProperties { get; } =
        new HashSet<(Type, string)>
        {
            (typeof(BillOfMaterialsItem), nameof(BillOfMaterialsItem.Quantity))
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(Operation), nameof(Operation.ProcessParameters))] = ToChildren(
                nameof(OperationUserField.Operation_Id),
                nameof(OperationUserField.Operation_IsDeleted)),
            [(typeof(BillOfMaterials), nameof(BillOfMaterials.BillOfMaterialsItems))] = ToChildren(
                nameof(BillOfMaterialsItem.BillOfMaterials_Id), nameof(BillOfMaterialsItem.BillOfMaterials_IsDeleted)),
            [(typeof(BillOfMaterials), nameof(BillOfMaterials.BillOfMaterialsUserFields))] = ToChildren(
                nameof(BillOfMaterialsUserField.BillOfMaterials_Id), nameof(BillOfMaterialsUserField.BillOfMaterials_IsDeleted)),
            [(typeof(BillOfMaterialsItem), nameof(BillOfMaterialsItem.BillOfMaterials))] = ToParent(
                nameof(BillOfMaterialsItem.BillOfMaterials_Id), nameof(BillOfMaterialsItem.BillOfMaterials_IsDeleted)),
            [(typeof(BillOfMaterialsUserField), nameof(BillOfMaterialsUserField.BillOfMaterials))] = ToParent(
                nameof(BillOfMaterialsUserField.BillOfMaterials_Id), nameof(BillOfMaterialsUserField.BillOfMaterials_IsDeleted)),
            [(typeof(OperationUserField), nameof(OperationUserField.Operation))] = ToParent(
                nameof(OperationUserField.Operation_Id), nameof(OperationUserField.Operation_IsDeleted)),
            [(typeof(MasterDataTemplate), nameof(MasterDataTemplate.UserFields))] = ToChildren(
                nameof(MasterDataTemplateUserField.MasterDataTemplate_Id), nameof(MasterDataTemplateUserField.MasterDataTemplate_IsDeleted)),
            [(typeof(BillOfMaterialsTemplate), nameof(BillOfMaterialsTemplate.UserFields))] = ToChildren(
                nameof(MasterDataTemplateUserField.MasterDataTemplate_Id), nameof(MasterDataTemplateUserField.MasterDataTemplate_IsDeleted)),
            [(typeof(MasterDataTemplateUserField), nameof(MasterDataTemplateUserField.MasterDataTemplate))] = ToParent(
                nameof(MasterDataTemplateUserField.MasterDataTemplate_Id), nameof(MasterDataTemplateUserField.MasterDataTemplate_IsDeleted))
        };
}
