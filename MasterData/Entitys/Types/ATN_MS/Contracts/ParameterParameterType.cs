namespace Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts;

/// <summary>
/// The parameter type of the automation parameter.
/// </summary>
public class ParameterParameterType
{
    /// <summary>
    /// The natural key identifier of the automation parameter for the Automation Node Type. Maximum length:
    /// 255
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The type of the automation parameter value.
    /// </summary>
    public DataType DataType { get; set; }

    /// <summary>
    /// The type of the parameter, it can be Array or Scalar.
    /// </summary>
    public ParameterType? ParameterType { get; set; }

    /// <summary>
    /// The value of the Automation Node Type Parameter Maximum length: 255
    /// </summary>
    public string? ParameterValue { get; set; }

    /// <summary>
    /// If set to true, the Automation Parameter will not be connected to the field devices and it cannot be
    /// modified from the Automation Gateway Server and will assume the value specified in the Default Value
    /// field.
    /// </summary>
    public bool? IsStatic { get; set; }

    /// <summary>
    /// If set to True, it indicates that the value of the Automation Parameter is restored to its value
    /// directly prior to the restart of the automation system, for example due to a failure.
    /// </summary>
    public bool? IsPersistent { get; set; }

    /// <summary>
    /// The values of the Automation Node Type Parameter in case of Array Data Type.
    /// </summary>
    public List<string>? ParameterValues { get; set; }
}
