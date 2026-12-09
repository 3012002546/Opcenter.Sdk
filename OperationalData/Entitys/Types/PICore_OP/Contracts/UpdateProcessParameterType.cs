namespace Opcenter.Sdk.OperationalData.Entitys.Types.PICore_OP.Contracts;

/// <summary>
/// Represents the UpdateProcessParameterType value used by Opcenter.
/// </summary>
public class UpdateProcessParameterType
{
    /// <summary>
    /// The Opcenter Id input field.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// The Opcenter ParameterValue input field. Maximum length: 255.
    /// </summary>
    public string? ParameterValue { get; set; }

    /// <summary>
    /// The Opcenter ParameterLimitLow input field. Maximum length: 255.
    /// </summary>
    public string? ParameterLimitLow { get; set; }

    /// <summary>
    /// The Opcenter ParameterToleranceLow input field. Maximum length: 255.
    /// </summary>
    public string? ParameterToleranceLow { get; set; }

    /// <summary>
    /// The Opcenter ParameterToleranceHigh input field. Maximum length: 255.
    /// </summary>
    public string? ParameterToleranceHigh { get; set; }

    /// <summary>
    /// The Opcenter ParameterLimitHigh input field. Maximum length: 255.
    /// </summary>
    public string? ParameterLimitHigh { get; set; }

    /// <summary>
    /// The Opcenter ParameterActualValue input field. Maximum length: 255.
    /// </summary>
    public string? ParameterActualValue { get; set; }

    /// <summary>
    /// The Opcenter EquipmentNId input field. Maximum length: 255.
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// The Opcenter ParameterNId input field. Maximum length: 255.
    /// </summary>
    public string? ParameterNId { get; set; }

    /// <summary>
    /// The Opcenter WorkProcessVariableNId input field. Maximum length: 255.
    /// </summary>
    public string? WorkProcessVariableNId { get; set; }

    /// <summary>
    /// The Opcenter TaskParameterNId input field. Maximum length: 255.
    /// </summary>
    public string? TaskParameterNId { get; set; }
}
