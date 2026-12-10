using Opcenter.Sdk.Librarys.CHR_OP.Entities;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class CHR_OPMappings : StandardEntityMappings
{
    protected override IReadOnlyDictionary<Type, string> Tables { get; } = new Dictionary<Type, string>
    {
        [typeof(InspectionOrder)] = "dbo.InspectionOrder_Si_2142042601",
        [typeof(InspectionOrderOperation)] = "dbo.InspectionOrderOpe_1945494355",
        [typeof(InspectionOrderOperationWorkProcess)] = "dbo.InspectionOrderOper_393142955",
        [typeof(InspectionSample)] = "dbo.InspectionSample_S_1984849077",
        [typeof(InspectionValue)] = "dbo.InspectionValue_Siem_97476695",
        [typeof(PartBasedInspectionExecutionCriteria)] = "dbo.PartBasedInspectio_1576723625",
        [typeof(RuntimeCharacteristicRepresentation)] = "dbo.RuntimeCharacteris_1195087565",
        [typeof(VisualDetectedFailure)] = "dbo.VisualDetectedFailu_686437194"
    };

    protected override IReadOnlyDictionary<(Type Entity, string Property), bool> DatabaseNullability { get; } =
        new Dictionary<(Type, string), bool>
        {
            [(typeof(InspectionOrderOperationWorkProcess), nameof(InspectionOrderOperationWorkProcess.InspectionCounter))] = true,
            [(typeof(InspectionOrderOperationWorkProcess), nameof(InspectionOrderOperationWorkProcess.InspectionOrderOperationNId))] = true,
            [(typeof(InspectionOrderOperationWorkProcess), nameof(InspectionOrderOperationWorkProcess.TriggeredCommandChainId))] = true,
            [(typeof(InspectionOrderOperationWorkProcess), nameof(InspectionOrderOperationWorkProcess.WorkProcessId))] = true,
            [(typeof(InspectionValue), nameof(InspectionValue.CharacteristicType))] = true,
            [(typeof(PartBasedInspectionExecutionCriteria), nameof(PartBasedInspectionExecutionCriteria.NId))] = true,
            [(typeof(RuntimeCharacteristicRepresentation), nameof(RuntimeCharacteristicRepresentation.ChrReprSampleSize))] = true,
            [(typeof(RuntimeCharacteristicRepresentation), nameof(RuntimeCharacteristicRepresentation.MandatoryExecutionsCompleted))] = true,
            [(typeof(RuntimeCharacteristicRepresentation), nameof(RuntimeCharacteristicRepresentation.NId))] = true,
            [(typeof(VisualDetectedFailure), nameof(VisualDetectedFailure.CharacteristicType))] = true
        };

    protected override IReadOnlySet<(Type Entity, string Property)> OwnedProperties { get; } =
        new HashSet<(Type, string)>
        {
            (typeof(InspectionOrder), nameof(InspectionOrder.Status)),
            (typeof(RuntimeCharacteristicRepresentation), nameof(RuntimeCharacteristicRepresentation.LowerTolerance)),
            (typeof(RuntimeCharacteristicRepresentation), nameof(RuntimeCharacteristicRepresentation.NominalValue)),
            (typeof(RuntimeCharacteristicRepresentation), nameof(RuntimeCharacteristicRepresentation.UpperTolerance))
        };

    protected override IReadOnlyDictionary<(Type Entity, string Property), string> Navigations { get; } =
        new Dictionary<(Type, string), string>
        {
            [(typeof(InspectionOrder), nameof(InspectionOrder.InspectionOrderOperations))] = ToChildren(
                nameof(InspectionOrderOperation.InspectionOrder_Id), nameof(InspectionOrderOperation.InspectionOrder_IsDeleted)),
            [(typeof(InspectionOrderOperation), nameof(InspectionOrderOperation.InspectionOrder))] = ToParent(
                nameof(InspectionOrderOperation.InspectionOrder_Id), nameof(InspectionOrderOperation.InspectionOrder_IsDeleted)),
            [(typeof(InspectionSample), nameof(InspectionSample.InspectionValues))] = ToChildren(
                nameof(InspectionValue.InspectionSample_Id), nameof(InspectionValue.InspectionSample_IsDeleted)),
            [(typeof(InspectionSample), nameof(InspectionSample.VisualDetectedFailures))] = ToChildren(
                nameof(VisualDetectedFailure.InspectionSample_Id), nameof(VisualDetectedFailure.InspectionSample_IsDeleted)),
            [(typeof(InspectionValue), nameof(InspectionValue.InspectionSample))] = ToParent(
                nameof(InspectionValue.InspectionSample_Id), nameof(InspectionValue.InspectionSample_IsDeleted)),
            [(typeof(VisualDetectedFailure), nameof(VisualDetectedFailure.InspectionSample))] = ToParent(
                nameof(VisualDetectedFailure.InspectionSample_Id), nameof(VisualDetectedFailure.InspectionSample_IsDeleted))
        };
}
