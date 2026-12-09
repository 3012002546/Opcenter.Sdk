namespace Opcenter.Sdk.MasterData.Entitys.Types.PICore_MS.Contracts;

/// <summary>
/// Use this parameter type to define a parameter that can be added to a Work Master Operation. For each
/// parameter it is allowed to override the target parameter value.
/// </summary>
public class ParameterSpecificationFromCatalog
{
    /// <summary>
    /// The natural identifier of the operation parameter. Maximum length: 255
    /// </summary>
    public string ParameterNId { get; set; } = string.Empty;

    /// <summary>
    /// The target value of the parameter in the context of a Work Master Operation. Maximum length: 255
    /// </summary>
    public string? ParameterTargetValue { get; set; }

    /// <summary>
    /// Highest limit of the parameter value. Maximum length: 255
    /// </summary>
    public string? ParameterLimitHigh { get; set; }

    /// <summary>
    /// Lowest limit of the parameter value. Maximum length: 255
    /// </summary>
    public string? ParameterLimitLow { get; set; }

    /// <summary>
    /// Highest tolerance of the parameter value. Maximum length: 255
    /// </summary>
    public string? ParameterToleranceHigh { get; set; }

    /// <summary>
    /// Lowest tolerance of the parameter value. Maximum length: 255
    /// </summary>
    public string? ParameterToleranceLow { get; set; }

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
    /// The Process Definition corresponding to the Process Definition of deviation to launch if any limit is
    /// reached during the process. Maximum length: 255
    /// </summary>
    public string? ProcessDefinitionNId { get; set; }

    /// <summary>
    /// Revision of the Process Definition. An empty field implies the use of the current revision of the
    /// Process Definition. Maximum length: 255
    /// </summary>
    public string? ProcessDefinitionRevision { get; set; }

    /// <summary>
    /// The natural identifier of the Unit of Measure used to express the parameter target value. Maximum
    /// length: 255
    /// </summary>
    public string? ParameterUoMNId { get; set; }

    /// <summary>
    /// Indicates that the current revision of the given Process Definition will be retrieved during runtime.�
    /// If set to true, any previous value of the property ProcessDefinitionRevision will be deleted.
    /// </summary>
    public bool? SetToUseCurrentRevisionOfProcessDefinition { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// Specifies if the updates to the Parameters of Work Order or Work Order Operation, must be traced to
    /// generate Production History Record.
    /// </summary>
    public bool? TraceChangeDetails { get; set; }
}
