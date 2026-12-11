using Opcenter.Sdk.Librarys.WI_OP.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class WI_OPMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(WorkInstruction)] = "dbo.WorkInstruction_Si_1625357712",
        [typeof(WorkInstructionParameter)] = "dbo.WorkInstructionPara_177782920",
        [typeof(WorkInstructionSection)] = "dbo.WorkInstructionSect_440022636",
        [typeof(WorkInstructionStep)] = "dbo.WorkInstructionStep_378352642",
        [typeof(WorkInstructionStepItem)] = "dbo.WorkInstructionStepIt_1299831",
        [typeof(WorkInstructionStepItemLimit)] = "dbo.WorkInstructionStep_626862590"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(WorkInstruction), nameof(WorkInstruction.NId))] = true,
            [(typeof(WorkInstructionParameter), nameof(WorkInstructionParameter.Direction))] = true,
            [(typeof(WorkInstructionParameter), nameof(WorkInstructionParameter.IsReadOnly))] = true,
            [(typeof(WorkInstructionParameter), nameof(WorkInstructionParameter.NId))] = true,
            [(typeof(WorkInstructionParameter), nameof(WorkInstructionParameter.ParameterType))] = true,
            [(typeof(WorkInstructionSection), nameof(WorkInstructionSection.IsCompleted))] = true,
            [(typeof(WorkInstructionSection), nameof(WorkInstructionSection.NId))] = true,
            [(typeof(WorkInstructionStep), nameof(WorkInstructionStep.IsCompleted))] = true,
            [(typeof(WorkInstructionStep), nameof(WorkInstructionStep.NId))] = true,
            [(typeof(WorkInstructionStep), nameof(WorkInstructionStep.Type))] = true,
            [(typeof(WorkInstructionStepItem), nameof(WorkInstructionStepItem.AcquisitionBehavior))] = true,
            [(typeof(WorkInstructionStepItem), nameof(WorkInstructionStepItem.InstanceNumber))] = true,
            [(typeof(WorkInstructionStepItem), nameof(WorkInstructionStepItem.IsCompleted))] = true,
            [(typeof(WorkInstructionStepItem), nameof(WorkInstructionStepItem.ItemNId))] = true,
            [(typeof(WorkInstructionStepItem), nameof(WorkInstructionStepItem.StepNId))] = true,
            [(typeof(WorkInstructionStepItemLimit), nameof(WorkInstructionStepItemLimit.ItemNId))] = true
        };

    protected override IReadOnlySet<(Type Entity, string Property)> OwnedProperties { get; } =
        new HashSet<(Type, string)>
        {
            (typeof(WorkInstruction), nameof(WorkInstruction.Design)),
            (typeof(WorkInstruction), nameof(WorkInstruction.Status))
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(WorkInstruction), nameof(WorkInstruction.Parameters))] = ToChildren(
                nameof(WorkInstructionParameter.WorkInstruction_Id),
                nameof(WorkInstructionParameter.WorkInstruction_IsDeleted)),
            [(typeof(WorkInstruction), nameof(WorkInstruction.Sections))] = ToChildren(
                nameof(WorkInstructionSection.WorkInstruction_Id),
                nameof(WorkInstructionSection.WorkInstruction_IsDeleted)),
            [(typeof(WorkInstructionSection), nameof(WorkInstructionSection.Steps))] = ToChildren(
                nameof(WorkInstructionStep.WorkInstructionSection_Id),
                nameof(WorkInstructionStep.WorkInstructionSection_IsDeleted)),
            [(typeof(WorkInstructionStep), nameof(WorkInstructionStep.Items))] = ToChildren(
                nameof(WorkInstructionStepItem.WorkInstructionStep_Id),
                nameof(WorkInstructionStepItem.WorkInstructionStep_IsDeleted)),
            [(typeof(WorkInstructionStepItem), nameof(WorkInstructionStepItem.Limit))] = ToChildren(
                nameof(WorkInstructionStepItemLimit.WorkInstructionStepItem_Id),
                nameof(WorkInstructionStepItemLimit.WorkInstructionStepItem_IsDeleted)),
            [(typeof(WorkInstructionParameter), nameof(WorkInstructionParameter.WorkInstruction))] = ToParent(
                nameof(WorkInstructionParameter.WorkInstruction_Id), nameof(WorkInstructionParameter.WorkInstruction_IsDeleted)),
            [(typeof(WorkInstructionSection), nameof(WorkInstructionSection.WorkInstruction))] = ToParent(
                nameof(WorkInstructionSection.WorkInstruction_Id), nameof(WorkInstructionSection.WorkInstruction_IsDeleted)),
            [(typeof(WorkInstructionStep), nameof(WorkInstructionStep.WorkInstructionSection))] = ToParent(
                nameof(WorkInstructionStep.WorkInstructionSection_Id), nameof(WorkInstructionStep.WorkInstructionSection_IsDeleted)),
            [(typeof(WorkInstructionStepItem), nameof(WorkInstructionStepItem.WorkInstructionStep))] = ToParent(
                nameof(WorkInstructionStepItem.WorkInstructionStep_Id), nameof(WorkInstructionStepItem.WorkInstructionStep_IsDeleted)),
            [(typeof(WorkInstructionStepItemLimit), nameof(WorkInstructionStepItemLimit.WorkInstructionStepItem))] = ToParent(
                nameof(WorkInstructionStepItemLimit.WorkInstructionStepItem_Id), nameof(WorkInstructionStepItemLimit.WorkInstructionStepItem_IsDeleted))
        };
}
