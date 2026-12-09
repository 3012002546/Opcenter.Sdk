using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.MasterData.Entitys.PICore_MS.Apps.PIProcessDefinition;

/// <summary>
/// Represents the catalog of process parameters. Starting from the process parameters here defined, you can
/// instantiate Operation Parameter Specifications or Work Master Header Parameters. The target value of the
/// catalog process parameters can be overridden in the derived instances
/// </summary>
[OpcenterApp(OpcenterApps.PIProcessDefinition)]
public class PIProcessDefinition_ParametersCatalogue : Entity<PIProcessDefinition_ParametersCatalogue>
{
    /// <summary>
    /// The natural key identifier of the parameter. Maximum length: 255 Part of the logical key in the
    /// Opcenter model.
    /// </summary>
    public string ParameterNId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the parameter.
    /// </summary>
    public string? ParameterName { get; set; }

    /// <summary>
    /// Additional information on the parameter.
    /// </summary>
    public string? ParameterDescription { get; set; }

    /// <summary>
    /// The default target value of the parameter. Maximum length: 255
    /// </summary>
    public string? ParameterTargetValue { get; set; }

    /// <summary>
    /// The data type of the parameter. Default: String
    /// </summary>
    public SupportedTypes? ParameterType { get; set; }

    /// <summary>
    /// The natural identifier of the Unit of Measure used to express the parameter target value. Maximum
    /// length: 255
    /// </summary>
    public string? ParameterUoMNId { get; set; }

    /// <summary>
    /// Lowest limit of the parameter value. Maximum length: 255
    /// </summary>
    public string? ParameterLimitLow { get; set; }

    /// <summary>
    /// Lowest tolerance of the parameter value. Maximum length: 255
    /// </summary>
    public string? ParameterToleranceLow { get; set; }

    /// <summary>
    /// Highest tolerance of the parameter value. Maximum length: 255
    /// </summary>
    public string? ParameterToleranceHigh { get; set; }

    /// <summary>
    /// Highest limit of the parameter value. Maximum length: 255
    /// </summary>
    public string? ParameterLimitHigh { get; set; }

    /// <summary>
    /// Specifies if the target value must be scaled (according to the Order or Work Master/Work Order
    /// quantity) before to start the process. Default: false
    /// </summary>
    public bool? IsScaled { get; set; }

    /// <summary>
    /// Defines if the limits and tolerances are expressed in % instead of the value of ParameterUoMNId.
    /// Default: false
    /// </summary>
    public bool? IsLimitsInPercentage { get; set; }

    /// <summary>
    /// The Process Definition corresponding to the Process Definition of deviation to launch if any limit is
    /// reached during the process. Maximum length: 255
    /// </summary>
    public string? ProcessDefinitionNId { get; set; }

    /// <summary>
    /// Revision of the Process Definition. An empty field implies the use of the current revision of the
    /// Process Definition.
    /// </summary>
    public string? ProcessDefinitionRevision { get; set; }

    /// <summary>
    /// Specifies if the updates to the Parameters of Work Order or Work Order Operation, must be traced to
    /// generate Production History Record. Default: false
    /// </summary>
    public bool? TraceChangeDetails { get; set; }
}
