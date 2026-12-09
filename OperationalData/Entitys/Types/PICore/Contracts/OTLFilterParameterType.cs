namespace Opcenter.Sdk.OperationalData.Entitys.Types.PICore.Contracts;

/// <summary>
/// Use this parameter type to define a filter NId and its value.
/// </summary>
public class OTLFilterParameterType
{
    /// <summary>
    /// The natural key identifier of the filter. Maximum length: 255
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The actual value of the filter. Maximum length: 255
    /// </summary>
    public string FieldValue { get; set; } = string.Empty;
}
