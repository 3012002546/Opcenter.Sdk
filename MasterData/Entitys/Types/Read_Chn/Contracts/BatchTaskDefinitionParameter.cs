namespace Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts;

/// <summary>
/// Use this parameter type if you are dealing with a MES relevant batch parameter structure.
/// </summary>
public class BatchTaskDefinitionParameter
{
    /// <summary>
    /// The parameter name. Maximum length: 255
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The control system parameter unique identifier. Maximum length: 255
    /// </summary>
    public string? ParameterId { get; set; }

    /// <summary>
    /// It indicates wether the parameter is an input, an output or a process parameter. Maximum length: 255
    /// </summary>
    public string UsageType { get; set; } = string.Empty;

    /// <summary>
    /// The material natural identifier. Maximum length: 255
    /// </summary>
    public string? MaterialName { get; set; }

    /// <summary>
    /// The identifier assigned to the material by the control system. Maximum length: 255
    /// </summary>
    public string? MaterialCode { get; set; }

    /// <summary>
    /// The UoM natural identifier. Maximum length: 255
    /// </summary>
    public string UoMName { get; set; } = string.Empty;

    /// <summary>
    /// The data type of the parameter. Maximum length: 255
    /// </summary>
    public string ParameterType { get; set; } = string.Empty;

    /// <summary>
    /// The value of the parameter. Maximum length: 255
    /// </summary>
    public string? ParameterValue { get; set; }

    /// <summary>
    /// The minimum value the parameter can assume. Maximum length: 255
    /// </summary>
    public string? LowerValue { get; set; }

    /// <summary>
    /// The maximum value the parameter can reach. Maximum length: 255
    /// </summary>
    public string? UpperValue { get; set; }

    /// <summary>
    /// The target value of the parameter. Maximum length: 255
    /// </summary>
    public string? SetPoint { get; set; }

    /// <summary>
    /// Identifies the parameter as belonging to a formula or not.
    /// </summary>
    public bool IsFormula { get; set; }

    /// <summary>
    /// The type of data stored in the parameter. Maximum length: 255
    /// </summary>
    public string? DataType { get; set; }

    /// <summary>
    /// The code which uniquely identifies the datatype in the control system. Maximum length: 255
    /// </summary>
    public string? DataTypeId { get; set; }
}
