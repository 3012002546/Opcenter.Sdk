using Opcenter.Sdk.Librarys.BPF_OP.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class BPF_OPMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(WorkProcess)] = "dbo.WorkProcess_Siemen_1784161351",
        [typeof(WorkProcessContext)] = "dbo.WorkProcessContext_1676070624",
        [typeof(WorkProcessContextUserField)] = "dbo.WorkProcessContextU_899726672",
        [typeof(WorkProcessElement)] = "dbo.WorkProcessElement__629441486",
        [typeof(WorkProcessFlowElementToken)] = "dbo.WorkProcessFlowElem_253172817",
        [typeof(WorkProcessLink)] = "dbo.WorkProcessLink_Si_1820059210",
        [typeof(WorkProcessModel)] = "dbo.WorkProcessModel_S_2133967606",
        [typeof(WorkProcessSequenceFlowToken)] = "dbo.WorkProcessSequenc_1315172692",
        [typeof(WorkProcessVariable)] = "dbo.WorkProcessVariable_519271362"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(WorkProcess), nameof(WorkProcess.Depth))] = true,
            [(typeof(WorkProcess), nameof(WorkProcess.NId))] = true,
            [(typeof(WorkProcess), nameof(WorkProcess.ProcessDefinitionTimestamp))] = true,
            [(typeof(WorkProcessContext), nameof(WorkProcessContext.NId))] = true,
            [(typeof(WorkProcessContextUserField), nameof(WorkProcessContextUserField.NId))] = true,
            [(typeof(WorkProcessContextUserField), nameof(WorkProcessContextUserField.UserFieldType))] = true,
            [(typeof(WorkProcessElement), nameof(WorkProcessElement.ElementType))] = true,
            [(typeof(WorkProcessElement), nameof(WorkProcessElement.NId))] = true,
            [(typeof(WorkProcessFlowElementToken), nameof(WorkProcessFlowElementToken.ElementId))] = true,
            [(typeof(WorkProcessFlowElementToken), nameof(WorkProcessFlowElementToken.ElementType))] = true,
            [(typeof(WorkProcessFlowElementToken), nameof(WorkProcessFlowElementToken.Iteration))] = true,
            [(typeof(WorkProcessFlowElementToken), nameof(WorkProcessFlowElementToken.LoopMaximum))] = true,
            [(typeof(WorkProcessFlowElementToken), nameof(WorkProcessFlowElementToken.RunNumber))] = true,
            [(typeof(WorkProcessFlowElementToken), nameof(WorkProcessFlowElementToken.Status))] = true,
            [(typeof(WorkProcessModel), nameof(WorkProcessModel.ProcessDefinitionNId))] = true,
            [(typeof(WorkProcessModel), nameof(WorkProcessModel.ProcessDefinitionRevision))] = true,
            [(typeof(WorkProcessModel), nameof(WorkProcessModel.Timestamp))] = true,
            [(typeof(WorkProcessSequenceFlowToken), nameof(WorkProcessSequenceFlowToken.RunNumber))] = true,
            [(typeof(WorkProcessSequenceFlowToken), nameof(WorkProcessSequenceFlowToken.SequenceFlowId))] = true,
            [(typeof(WorkProcessSequenceFlowToken), nameof(WorkProcessSequenceFlowToken.Status))] = true,
            [(typeof(WorkProcessSequenceFlowToken), nameof(WorkProcessSequenceFlowToken.ToElementId))] = true,
            [(typeof(WorkProcessVariable), nameof(WorkProcessVariable.Direction))] = true,
            [(typeof(WorkProcessVariable), nameof(WorkProcessVariable.NId))] = true,
            [(typeof(WorkProcessVariable), nameof(WorkProcessVariable.VariableType))] = true
        };

    protected override IReadOnlySet<(Type Entity, string Property)> OwnedProperties { get; } =
        new HashSet<(Type, string)>
        {
            (typeof(WorkProcess), nameof(WorkProcess.Status)),
            (typeof(WorkProcessModel), nameof(WorkProcessModel.Design))
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(WorkProcess), nameof(WorkProcess.Variables))] = ToChildren(
                nameof(WorkProcessVariable.WorkProcess_Id),
                nameof(WorkProcessVariable.WorkProcess_IsDeleted)),
            [(typeof(WorkProcess), nameof(WorkProcess.Contexts))] = ToChildren(
                nameof(WorkProcessContext.WorkProcess_Id),
                nameof(WorkProcessContext.WorkProcess_IsDeleted)),
            [(typeof(WorkProcess), nameof(WorkProcess.WorkProcesses))] = ToChildren(
                nameof(WorkProcess.ParentWorkProcess_Id),
                nameof(WorkProcess.ParentWorkProcess_IsDeleted)),
            [(typeof(WorkProcessContext), nameof(WorkProcessContext.UserFields))] = ToChildren(
                nameof(WorkProcessContextUserField.Context_Id),
                nameof(WorkProcessContextUserField.Context_IsDeleted)),
            [(typeof(WorkProcessElement), nameof(WorkProcessElement.Outgoing))] = ToChildren(
                nameof(WorkProcessLink.FromElement_Id),
                nameof(WorkProcessLink.FromElement_IsDeleted)),
            [(typeof(WorkProcessElement), nameof(WorkProcessElement.Incoming))] = ToChildren(
                nameof(WorkProcessLink.ToElement_Id),
                nameof(WorkProcessLink.ToElement_IsDeleted)),
            [(typeof(WorkProcessModel), nameof(WorkProcessModel.Elements))] = ToChildren(
                nameof(WorkProcessElement.Model_Id),
                nameof(WorkProcessElement.Model_IsDeleted)),
            [(typeof(WorkProcess), nameof(WorkProcess.ParentWorkProcess))] = ToParent(
                nameof(WorkProcess.ParentWorkProcess_Id), nameof(WorkProcess.ParentWorkProcess_IsDeleted)),
            [(typeof(WorkProcessContext), nameof(WorkProcessContext.WorkProcess))] = ToParent(
                nameof(WorkProcessContext.WorkProcess_Id), nameof(WorkProcessContext.WorkProcess_IsDeleted)),
            [(typeof(WorkProcessContextUserField), nameof(WorkProcessContextUserField.Context))] = ToParent(
                nameof(WorkProcessContextUserField.Context_Id), nameof(WorkProcessContextUserField.Context_IsDeleted)),
            [(typeof(WorkProcessElement), nameof(WorkProcessElement.Model))] = ToParent(
                nameof(WorkProcessElement.Model_Id), nameof(WorkProcessElement.Model_IsDeleted)),
            [(typeof(WorkProcessFlowElementToken), nameof(WorkProcessFlowElementToken.WorkProcess))] = ToParent(
                nameof(WorkProcessFlowElementToken.WorkProcess_Id), nameof(WorkProcessFlowElementToken.WorkProcess_IsDeleted)),
            [(typeof(WorkProcessLink), nameof(WorkProcessLink.FromElement))] = ToParent(
                nameof(WorkProcessLink.FromElement_Id), nameof(WorkProcessLink.FromElement_IsDeleted)),
            [(typeof(WorkProcessLink), nameof(WorkProcessLink.ToElement))] = ToParent(
                nameof(WorkProcessLink.ToElement_Id), nameof(WorkProcessLink.ToElement_IsDeleted)),
            [(typeof(WorkProcessSequenceFlowToken), nameof(WorkProcessSequenceFlowToken.WorkProcess))] = ToParent(
                nameof(WorkProcessSequenceFlowToken.WorkProcess_Id), nameof(WorkProcessSequenceFlowToken.WorkProcess_IsDeleted)),
            [(typeof(WorkProcessVariable), nameof(WorkProcessVariable.WorkProcess))] = ToParent(
                nameof(WorkProcessVariable.WorkProcess_Id), nameof(WorkProcessVariable.WorkProcess_IsDeleted))
        };
}
