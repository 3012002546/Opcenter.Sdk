using BPF_MS = Opcenter.Sdk.Librarys.BPF_MS.Entities;
using BPF_OP = Opcenter.Sdk.Librarys.BPF_OP.Entities;
using CHR_MS = Opcenter.Sdk.Librarys.CHR_MS.Entities;
using ES_MS = Opcenter.Sdk.Librarys.ES_MS.Entities;
using MAT_OP = Opcenter.Sdk.Librarys.MAT_OP.Entities;
using Sampling_OP = Opcenter.Sdk.Librarys.Sampling_OP.Entities;
using UDM_OP = Opcenter.Sdk.Librarys.UDM_OP.Entities;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the Sampling App.
/// </summary>
public static class SamplingApp
{
    /// <summary>
    /// Queries the AttributiveCharacteristicSpecification entity set.
    /// </summary>
    public static ODataEntitySet<CHR_MS.AttributiveCharacteristicSpecification> AttributiveCharacteristicSpecifications { get; } = new(OpcenterApps.Sampling, nameof(CHR_MS.AttributiveCharacteristicSpecification));

    /// <summary>
    /// Queries the CharacteristicRepresentationFrequency entity set.
    /// </summary>
    public static ODataEntitySet<CHR_MS.CharacteristicRepresentationFrequency> CharacteristicRepresentationFrequencies { get; } = new(OpcenterApps.Sampling, nameof(CHR_MS.CharacteristicRepresentationFrequency));

    /// <summary>
    /// Queries the CharacteristicRepresentation entity set.
    /// </summary>
    public static ODataEntitySet<CHR_MS.CharacteristicRepresentation> CharacteristicRepresentations { get; } = new(OpcenterApps.Sampling, nameof(CHR_MS.CharacteristicRepresentation));

    /// <summary>
    /// Queries the CharacteristicSpecification entity set.
    /// </summary>
    public static ODataEntitySet<CHR_MS.CharacteristicSpecification> CharacteristicSpecifications { get; } = new(OpcenterApps.Sampling, nameof(CHR_MS.CharacteristicSpecification));

    /// <summary>
    /// Queries the InspectionOperation entity set.
    /// </summary>
    public static ODataEntitySet<CHR_MS.InspectionOperation> InspectionOperations { get; } = new(OpcenterApps.Sampling, nameof(CHR_MS.InspectionOperation));

    /// <summary>
    /// Queries the MaterialLot entity set.
    /// </summary>
    public static ODataEntitySet<MAT_OP.MaterialLot> MaterialLots { get; } = new(OpcenterApps.Sampling, nameof(MAT_OP.MaterialLot));

    /// <summary>
    /// Queries the MaterialTrackingUnitAggregate entity set.
    /// </summary>
    public static ODataEntitySet<MAT_OP.MaterialTrackingUnitAggregate> MaterialTrackingUnitAggregates { get; } = new(OpcenterApps.Sampling, nameof(MAT_OP.MaterialTrackingUnitAggregate));

    /// <summary>
    /// Queries the MaterialTrackingUnit entity set.
    /// </summary>
    public static ODataEntitySet<MAT_OP.MaterialTrackingUnit> MaterialTrackingUnits { get; } = new(OpcenterApps.Sampling, nameof(MAT_OP.MaterialTrackingUnit));

    /// <summary>
    /// Queries the ProcessContextDefinition entity set.
    /// </summary>
    public static ODataEntitySet<BPF_MS.ProcessContextDefinition> ProcessContextDefinitions { get; } = new(OpcenterApps.Sampling, nameof(BPF_MS.ProcessContextDefinition));

    /// <summary>
    /// Queries the ProcessDefinition entity set.
    /// </summary>
    public static ODataEntitySet<BPF_MS.ProcessDefinition> ProcessDefinitions { get; } = new(OpcenterApps.Sampling, nameof(BPF_MS.ProcessDefinition));

    /// <summary>
    /// Queries the SampleResult entity set.
    /// </summary>
    public static ODataEntitySet<Sampling_OP.SampleResult> SampleResults { get; } = new(OpcenterApps.Sampling, nameof(Sampling_OP.SampleResult));

    /// <summary>
    /// Queries the Sample entity set.
    /// </summary>
    public static ODataEntitySet<Sampling_OP.Sample> Samples { get; } = new(OpcenterApps.Sampling, nameof(Sampling_OP.Sample));

    /// <summary>
    /// Queries the ScenarioConfiguration entity set.
    /// </summary>
    public static ODataEntitySet<ES_MS.ScenarioConfiguration> ScenarioConfigurations { get; } = new(OpcenterApps.Sampling, nameof(ES_MS.ScenarioConfiguration));

    /// <summary>
    /// Queries the VariableCharacteristicSpecification entity set.
    /// </summary>
    public static ODataEntitySet<CHR_MS.VariableCharacteristicSpecification> VariableCharacteristicSpecifications { get; } = new(OpcenterApps.Sampling, nameof(CHR_MS.VariableCharacteristicSpecification));

    /// <summary>
    /// Queries the VisualCharacteristicSpecification entity set.
    /// </summary>
    public static ODataEntitySet<CHR_MS.VisualCharacteristicSpecification> VisualCharacteristicSpecifications { get; } = new(OpcenterApps.Sampling, nameof(CHR_MS.VisualCharacteristicSpecification));

    /// <summary>
    /// Queries the WorkOrderOperation entity set.
    /// </summary>
    public static ODataEntitySet<UDM_OP.WorkOrderOperation> WorkOrderOperations { get; } = new(OpcenterApps.Sampling, nameof(UDM_OP.WorkOrderOperation));

    /// <summary>
    /// Queries the WorkOrder entity set.
    /// </summary>
    public static ODataEntitySet<UDM_OP.WorkOrder> WorkOrders { get; } = new(OpcenterApps.Sampling, nameof(UDM_OP.WorkOrder));

    /// <summary>
    /// Queries the WorkProcess entity set.
    /// </summary>
    public static ODataEntitySet<BPF_OP.WorkProcess> WorkProcesses { get; } = new(OpcenterApps.Sampling, nameof(BPF_OP.WorkProcess));
}
