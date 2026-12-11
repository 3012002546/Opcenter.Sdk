using Opcenter.Sdk.Librarys.TSK_MS.Entities;
using global::SqlSugar;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class TSK_MSMappings : StandardEntityMappings
{
    private const string TaskContextDefinitionTable = "dbo.TaskContextDefinit_1640870777";
    private const string TaskDefinitionTable = "dbo.TaskDefinition_Sieme_81158749";

    private static readonly AssociationTable DefinitionContexts = new(
        typeof(TaskDefinitionContextLink),
        "dbo.TaskDefinition-To-_1465469215",
        new(TaskContextDefinitionTable,
            nameof(TaskDefinitionContextLink.TaskContextDefinition_Id),
            nameof(TaskDefinitionContextLink.TaskContextDefinition_IsDeleted)),
        new(TaskDefinitionTable,
            nameof(TaskDefinitionContextLink.TaskDefinition_Id),
            nameof(TaskDefinitionContextLink.TaskDefinition_IsDeleted)));

    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(TaskDefinitionContextLink)] = DefinitionContexts.Table,
        [typeof(TaskContextDefinition)] = TaskContextDefinitionTable,
        [typeof(TaskContextDefinitionUserField)] = "dbo.TaskContextDefiniti_958191086",
        [typeof(TaskDefinition)] = TaskDefinitionTable,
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
            [(typeof(TaskContextDefinition), nameof(TaskContextDefinition.UserFields))] = ToChildren(
                nameof(TaskContextDefinitionUserField.TaskContextDefinition_Id),
                nameof(TaskContextDefinitionUserField.TaskContextDefinition_IsDeleted)),
            [(typeof(TaskContextDefinitionUserField), nameof(TaskContextDefinitionUserField.TaskContextDefinition))] = ToParent(
                nameof(TaskContextDefinitionUserField.TaskContextDefinition_Id), nameof(TaskContextDefinitionUserField.TaskContextDefinition_IsDeleted)),
            [(typeof(TaskDefinition), nameof(TaskDefinition.TaskDefinitionParameters))] = ToChildren(
                nameof(TaskDefinitionParameter.TaskDefinition_Id), nameof(TaskDefinitionParameter.TaskDefinition_IsDeleted)),
            [(typeof(TaskDefinitionParameter), nameof(TaskDefinitionParameter.TaskDefinition))] = ToParent(
                nameof(TaskDefinitionParameter.TaskDefinition_Id), nameof(TaskDefinitionParameter.TaskDefinition_IsDeleted))
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), Func<Navigate>> AssociationNavigations { get; } =
        new Dictionary<(Type, string), Func<Navigate>>
        {
            [(typeof(TaskContextDefinition), nameof(TaskContextDefinition.TaskDefinitions))] = DefinitionContexts.FromLeft,
            [(typeof(TaskDefinition), nameof(TaskDefinition.TaskContextDefinitions))] = DefinitionContexts.FromRight
        };

    internal sealed class TaskDefinitionContextLink
    {
        public Guid TaskContextDefinition_Id { get; set; }

        public long? TaskContextDefinition_IsDeleted { get; set; }

        public Guid TaskDefinition_Id { get; set; }

        public long? TaskDefinition_IsDeleted { get; set; }
    }
}
