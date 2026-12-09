using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.Entitys.Types.PICore.Contracts;

/// <summary>
/// Use this parameter type to define an Inspection Definition (Sample Definition) to be associated with a
/// Material Specification of a Work Master Operation.
/// </summary>
public class InspectionDefinitionsAssociatedToMaterialSpecification
{
    /// <summary>
    /// The identifier of the InspectionDefinition (Sample Definition). Maximum length: 255
    /// </summary>
    public string? InspectionDefinitionId { get; set; }

    /// <summary>
    /// The Revision of the InspectionDefinition (Sample Definition). Maximum length: 255
    /// </summary>
    public string? InspectionDefinitionRevision { get; set; }

    /// <summary>
    /// The name of the InspectionDefinition (Sample Definition). Maximum length: 255
    /// </summary>
    public string? InspectionDefinitionName { get; set; }

    /// <summary>
    /// The frequency of the inspection to be performed, such as Part Based or Time Based. Maximum length: 255
    /// </summary>
    public string? InspectionDefinitionFrequency { get; set; }

    /// <summary>
    /// The interval at which the Inspection will be executed, when the Frequency is selected as Part Based or
    /// Time Based.
    /// </summary>
    public decimal? InspectionDefinitionFrequencyValue { get; set; }

    /// <summary>
    /// The type of Sample recognized by the Laboratory. Maximum length: 255
    /// </summary>
    public string? SampleType { get; set; }

    /// <summary>
    /// The quantity of the Sample to be inspected.
    /// </summary>
    public QuantityParameterType? SampleQuantity { get; set; }

    /// <summary>
    /// The natural identifier of the Process Definition (associated with the Inspection Definition (Sample
    /// Definition)) that is intended to execute for quality execution purposes. Maximum length: 255
    /// </summary>
    public string? ProcessDefinitionNId { get; set; }

    /// <summary>
    /// The revision of the Process Definition. Maximum length: 255
    /// </summary>
    public string? ProcessDefinitionRevision { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? TimeBasedScheduleMode { get; set; }
}
