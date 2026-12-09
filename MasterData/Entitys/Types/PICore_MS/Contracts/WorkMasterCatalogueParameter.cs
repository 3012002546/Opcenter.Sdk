namespace Opcenter.Sdk.MasterData.Entitys.Types.PICore_MS.Contracts;

/// <summary>
/// Use this data structure to define a catalog parameter that can be added to a Work Master or to a Work
/// Master procedure item. For each catalog parameter it is possible to override the target parameter value.
/// </summary>
public class WorkMasterCatalogueParameter
{
    /// <summary>
    /// The natural identifier of the catalogue parameter. Maximum length: 255
    /// </summary>
    public string ParameterNId { get; set; } = string.Empty;

    /// <summary>
    /// The target value of the catalogue parameter in the context of the specific Work Master Header. Maximum
    /// length: 255
    /// </summary>
    public string? ParameterTargetValue { get; set; }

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
    /// Specifies if the updates to the Parameters of Work Order or Work Order Operation, must be traced to
    /// generate Production History Record.
    /// </summary>
    public bool? TraceChangeDetails { get; set; }
}
