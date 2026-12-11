using Opcenter.Sdk.Librarys.TSK_OP.Entities;
using Task = Opcenter.Sdk.Librarys.TSK_OP.Entities.Task;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class TSK_OPMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(Task)] = "dbo.Task_Siemens_Simati_357457326",
        [typeof(TaskContext)] = "dbo.TaskContext_Siemens_395418495",
        [typeof(TaskContextUserField)] = "dbo.TaskContextUserFie_1378904516",
        [typeof(TaskParameter)] = "dbo.TaskParameter_Sieme_400426804",
        [typeof(WorkflowGateway)] = "dbo.WorkflowGateway_Siem_11748377"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(Task), nameof(Task.ErrorCount))] = true,
            [(typeof(Task), nameof(Task.IsSkippable))] = true,
            [(typeof(Task), nameof(Task.NId))] = true,
            [(typeof(TaskContext), nameof(TaskContext.NId))] = true,
            [(typeof(TaskContextUserField), nameof(TaskContextUserField.NId))] = true,
            [(typeof(TaskContextUserField), nameof(TaskContextUserField.UserFieldType))] = true,
            [(typeof(TaskParameter), nameof(TaskParameter.Direction))] = true,
            [(typeof(TaskParameter), nameof(TaskParameter.IsReadOnly))] = true,
            [(typeof(TaskParameter), nameof(TaskParameter.NId))] = true,
            [(typeof(TaskParameter), nameof(TaskParameter.ParameterType))] = true,
            [(typeof(WorkflowGateway), nameof(WorkflowGateway.BlockCount))] = true,
            [(typeof(WorkflowGateway), nameof(WorkflowGateway.ContinueCount))] = true,
            [(typeof(WorkflowGateway), nameof(WorkflowGateway.NId))] = true,
            [(typeof(WorkflowGateway), nameof(WorkflowGateway.SiblingCount))] = true
        };

    protected override IReadOnlySet<(Type Entity, string Property)> OwnedProperties { get; } =
        new HashSet<(Type, string)>
        {
            (typeof(Task), nameof(Task.Status)),
            (typeof(Task), nameof(Task.TaskFlow))
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(Task), nameof(Task.Contexts))] = ToChildren(
                nameof(TaskContext.Task_Id),
                nameof(TaskContext.Task_IsDeleted)),
            [(typeof(TaskContext), nameof(TaskContext.UserFields))] = ToChildren(
                nameof(TaskContextUserField.TaskContext_Id),
                nameof(TaskContextUserField.TaskContext_IsDeleted)),
            [(typeof(Task), nameof(Task.TaskParameters))] = ToChildren(
                nameof(TaskParameter.Task_Id), nameof(TaskParameter.Task_IsDeleted)),
            [(typeof(TaskContext), nameof(TaskContext.Task))] = ToParent(
                nameof(TaskContext.Task_Id), nameof(TaskContext.Task_IsDeleted)),
            [(typeof(TaskContextUserField), nameof(TaskContextUserField.TaskContext))] = ToParent(
                nameof(TaskContextUserField.TaskContext_Id), nameof(TaskContextUserField.TaskContext_IsDeleted)),
            [(typeof(TaskParameter), nameof(TaskParameter.Task))] = ToParent(
                nameof(TaskParameter.Task_Id), nameof(TaskParameter.Task_IsDeleted))
        };
}
