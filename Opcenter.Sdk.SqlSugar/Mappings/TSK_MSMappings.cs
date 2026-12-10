using Opcenter.Sdk.Librarys.TSK_MS.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class TSK_MSMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(TaskContextDefinition)] = "dbo.TaskContextDefinit_1640870777",
        [typeof(TaskContextDefinitionUserField)] = "dbo.TaskContextDefiniti_958191086",
        [typeof(TaskDefinition)] = "dbo.TaskDefinition_Sieme_81158749",
        [typeof(TaskDefinitionParameter)] = "dbo.TaskDefinitionParam_745321786",
        [typeof(TaskType)] = "dbo.TaskType_Siemens_S_1938738239"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(TaskContextDefinition), nameof(TaskContextDefinition.NId))] = true,
            [(typeof(TaskContextDefinitionUserField), nameof(TaskContextDefinitionUserField.NId))] = true,
            [(typeof(TaskContextDefinitionUserField), nameof(TaskContextDefinitionUserField.UserFieldType))] = true,
            [(typeof(TaskDefinition), nameof(TaskDefinition.IsCurrent))] = true,
            [(typeof(TaskDefinition), nameof(TaskDefinition.NId))] = true,
            [(typeof(TaskDefinitionParameter), nameof(TaskDefinitionParameter.Direction))] = true,
            [(typeof(TaskDefinitionParameter), nameof(TaskDefinitionParameter.IsReadOnly))] = true,
            [(typeof(TaskDefinitionParameter), nameof(TaskDefinitionParameter.NId))] = true,
            [(typeof(TaskDefinitionParameter), nameof(TaskDefinitionParameter.ParameterType))] = true,
            [(typeof(TaskType), nameof(TaskType.NId))] = true
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(TaskContextDefinitionUserField), nameof(TaskContextDefinitionUserField.TaskContextDefinition))] = ToParent(
                nameof(TaskContextDefinitionUserField.TaskContextDefinition_Id), nameof(TaskContextDefinitionUserField.TaskContextDefinition_IsDeleted)),
            [(typeof(TaskDefinition), nameof(TaskDefinition.TaskDefinitionParameters))] = ToChildren(
                nameof(TaskDefinitionParameter.TaskDefinition_Id), nameof(TaskDefinitionParameter.TaskDefinition_IsDeleted)),
            [(typeof(TaskDefinitionParameter), nameof(TaskDefinitionParameter.TaskDefinition))] = ToParent(
                nameof(TaskDefinitionParameter.TaskDefinition_Id), nameof(TaskDefinitionParameter.TaskDefinition_IsDeleted))
        };
}
