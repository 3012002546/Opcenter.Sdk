namespace Opcenter.Sdk.MasterData.Entitys.Types.PICore_MS.Contracts;

/// <summary>
/// Use this data structure to define a parameter that can be added to a Work Master Operation. The data
/// structure is filled with data contained in a Process Definition.
/// </summary>
public class ParameterSpecificationFromProcessDefinition
{
    /// <summary>
    /// The natural identifier of the Parameter Specification. If this field is empty, the value of the
    /// ProcessDefinitionParameterNId is used. Maximum length: 255
    /// </summary>
    public string? ParameterNId { get; set; }

    /// <summary>
    /// The name assigned to the Parameter Specification. Maximum length: 255.
    /// </summary>
    public string? ParameterName { get; set; }

    /// <summary>
    /// Additional information on the Parameter Specification. Maximum length: 512.
    /// </summary>
    public string? ParameterDescription { get; set; }

    /// <summary>
    /// the natural identifier of the Process Definition. Maximum length: 255
    /// </summary>
    public string ProcessDefinitionNId { get; set; } = string.Empty;

    /// <summary>
    /// The revision of the Process Definition. If this field is empty, the current revision of the Process
    /// Definition is used. Maximum length: 128.
    /// </summary>
    public string? ProcessDefinitionRevision { get; set; }

    /// <summary>
    /// The natural key identifier of the Process Definition Parameter. Maximum length: 255
    /// </summary>
    public string ProcessDefinitionParameterNId { get; set; } = string.Empty;

    /// <summary>
    /// The target value of the parameter of the Operation in the context of a Work Master. Maximum length:
    /// 255
    /// </summary>
    public string? ParameterTargetValue { get; set; }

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
    /// The Process Definition corresponding to the Process Definition of deviation to launch if any limit is
    /// reached during the process. Maximum length: 255
    /// </summary>
    public string? ParameterProcessDefinitionNId { get; set; }

    /// <summary>
    /// Revision of the Process Definition. An empty field implies the use of the current revision of the
    /// Process Definition. Maximum length: 255
    /// </summary>
    public string? ParameterProcessDefinitionRevision { get; set; }
}
