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
        [typeof(VisualDetectedFailure)] = "dbo.VisualDetectedFailu_686437194",
        [typeof(RuntimeCharacteristicRepresentationContainer)] = "dbo.RuntimeCharacteristi_58800709",
        [typeof(InspectionAcquisitionContext)] = "dbo.InspectionAcquisiti_557646680",
        [typeof(InspectionExecutionEngine)] = "dbo.InspectionExecutio_1268541852",
        [typeof(TimeBasedInspectionExecutionEngine)] = "dbo.TimeBasedInspection_505718701",
        [typeof(PartBasedChrReprContainer)] = "dbo.PartBasedChrReprCon_649761839",
        [typeof(CandidateSerial)] = "dbo.CandidateSerial_Si_1322327770"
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
            [(typeof(VisualDetectedFailure), nameof(VisualDetectedFailure.CharacteristicType))] = true,
            [(typeof(CandidateSerial), nameof(CandidateSerial.NumberOfInspections))] = true,
            [(typeof(InspectionAcquisitionContext), nameof(InspectionAcquisitionContext.EquipmentNId))] = true,
            [(typeof(InspectionAcquisitionContext), nameof(InspectionAcquisitionContext.MaterialNId))] = true,
            [(typeof(InspectionAcquisitionContext), nameof(InspectionAcquisitionContext.MaterialRevision))] = true,
            [(typeof(InspectionAcquisitionContext), nameof(InspectionAcquisitionContext.RuntimeCharacteristicRepresentationNId))] = true,
            [(typeof(InspectionExecutionEngine), nameof(InspectionExecutionEngine.ActualCounter))] = true,
            [(typeof(InspectionExecutionEngine), nameof(InspectionExecutionEngine.CharacteristicRepresentationFrequencyValue))] = true,
            [(typeof(InspectionExecutionEngine), nameof(InspectionExecutionEngine.CharacteristicRepresentationRuntimeNumber))] = true,
            [(typeof(RuntimeCharacteristicRepresentationContainer), nameof(RuntimeCharacteristicRepresentationContainer.NId))] = true,
            [(typeof(TimeBasedInspectionExecutionEngine), nameof(TimeBasedInspectionExecutionEngine.CharacteristicRepresentationFrequencyValue))] = true,
            [(typeof(TimeBasedInspectionExecutionEngine), nameof(TimeBasedInspectionExecutionEngine.ExpectedQualityExecution))] = true
        };

    protected override IReadOnlySet<(Type Entity, string Property)> OwnedProperties { get; } =
        new HashSet<(Type, string)>
        {
            (typeof(InspectionOrder), nameof(InspectionOrder.Status)),
            (typeof(RuntimeCharacteristicRepresentation), nameof(RuntimeCharacteristicRepresentation.LowerTolerance)),
            (typeof(RuntimeCharacteristicRepresentation), nameof(RuntimeCharacteristicRepresentation.NominalValue)),
            (typeof(RuntimeCharacteristicRepresentation), nameof(RuntimeCharacteristicRepresentation.UpperTolerance)),
            (typeof(RuntimeCharacteristicRepresentation), nameof(RuntimeCharacteristicRepresentation.ScenarioConfiguration))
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
                nameof(VisualDetectedFailure.InspectionSample_Id), nameof(VisualDetectedFailure.InspectionSample_IsDeleted)),
            [(typeof(InspectionAcquisitionContext), nameof(InspectionAcquisitionContext.InspectionSamples))] = ToChildren(
                nameof(InspectionSample.InspectionAcquisitionContext_Id), nameof(InspectionSample.InspectionAcquisitionContext_IsDeleted)),
            [(typeof(InspectionSample), nameof(InspectionSample.InspectionAcquisitionContext))] = ToParent(
                nameof(InspectionSample.InspectionAcquisitionContext_Id), nameof(InspectionSample.InspectionAcquisitionContext_IsDeleted)),
            [(typeof(InspectionExecutionEngine), nameof(InspectionExecutionEngine.InspectionExecutionCriteria))] = ToParent(
                nameof(InspectionExecutionEngine.InspectionExecutionCriteria_Id), nameof(InspectionExecutionEngine.InspectionExecutionCriteria_IsDeleted)),
            [(typeof(TimeBasedInspectionExecutionEngine), nameof(TimeBasedInspectionExecutionEngine.TimeBasedInspectionExecutionCriteria))] = ToParent(
                nameof(TimeBasedInspectionExecutionEngine.TimeBasedInspectionExecutionCriteria_Id), nameof(TimeBasedInspectionExecutionEngine.TimeBasedInspectionExecutionCriteria_IsDeleted)),
            [(typeof(PartBasedInspectionExecutionCriteria), nameof(PartBasedInspectionExecutionCriteria.InspectionExecutionEngine))] = ToChildren(
                nameof(InspectionExecutionEngine.InspectionExecutionCriteria_Id), nameof(InspectionExecutionEngine.InspectionExecutionCriteria_IsDeleted)),
            [(typeof(PartBasedInspectionExecutionCriteria), nameof(PartBasedInspectionExecutionCriteria.TimeBasedInspectionExecutionEngine))] = ToChildren(
                nameof(TimeBasedInspectionExecutionEngine.TimeBasedInspectionExecutionCriteria_Id), nameof(TimeBasedInspectionExecutionEngine.TimeBasedInspectionExecutionCriteria_IsDeleted)),
            [(typeof(RuntimeCharacteristicRepresentation), nameof(RuntimeCharacteristicRepresentation.RuntimeChrReprContainer))] = ToParent(
                nameof(RuntimeCharacteristicRepresentation.RuntimeChrReprContainer_Id), nameof(RuntimeCharacteristicRepresentation.RuntimeChrReprContainer_IsDeleted)),
            [(typeof(RuntimeCharacteristicRepresentationContainer), nameof(RuntimeCharacteristicRepresentationContainer.RuntimeChrRepresentations))] = ToChildren(
                nameof(RuntimeCharacteristicRepresentation.RuntimeChrReprContainer_Id), nameof(RuntimeCharacteristicRepresentation.RuntimeChrReprContainer_IsDeleted))
        };
}
