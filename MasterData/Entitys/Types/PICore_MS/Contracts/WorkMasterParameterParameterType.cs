using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.MasterData.Entitys.Types.PICore_MS.Contracts;

/// <summary>
/// Work Master Parameter data
/// </summary>
public class WorkMasterParameterParameterType
{
    /// <summary>
    /// The natural identifier of the catalogue parameter. Maximum length: 255
    /// </summary>
    public string ParameterNId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Parameter. Maximum length: 255.
    /// </summary>
    public string? ParameterName { get; set; }

    /// <summary>
    /// Additional information on the Parameter. Maximum length: 512.
    /// </summary>
    public string? ParameterDescription { get; set; }

    /// <summary>
    /// The data type of the Parameter.
    /// </summary>
    public SupportedTypes? ParameterType { get; set; }

    /// <summary>
    /// The target value of the catalogue parameter in the context of the specific Work Master Header. Maximum
    /// length: 255
    /// </summary>
    public string? ParameterTargetValue { get; set; }

    /// <summary>
    /// The natural identifier of the Unit of Measure used to express the parameter target value. Maximum
    /// length: 255
    /// </summary>
    public string? ParameterUoMNId { get; set; }

    /// <summary>
    /// Specifies if the target value must be scaled (according to the Order or Work Master/Work Order
    /// quantity) before to start the process.
    /// </summary>
    public bool? IsScaled { get; set; }

    /// <summary>
    /// Defines if the limits and tolerances are expressed in % instead of the value of ParameterUoMNId.
    /// </summary>
    public bool? IsLimitsInPercentage { get; set; }

    /// <summary>
    /// Lowest limit of the parameter value. Maximum length: 255
    /// </summary>
    public string? ParameterLimitLow { get; set; }

    /// <summary>
    /// Highest limit of the parameter value. Maximum length: 255
    /// </summary>
    public string? ParameterLimitHigh { get; set; }

    /// <summary>
    /// Lowest tolerance of the parameter value. Maximum length: 255
    /// </summary>
    public string? ParameterToleranceLow { get; set; }

    /// <summary>
    /// Highest tolerance of the parameter value. Maximum length: 255
    /// </summary>
    public string? ParameterToleranceHigh { get; set; }

    /// <summary>
    /// The natural key identifier of the Equipment, to which the Parameter is associated. Maximum length: 255
    /// </summary>
    public string? EquipmentNId { get; set; }
}
