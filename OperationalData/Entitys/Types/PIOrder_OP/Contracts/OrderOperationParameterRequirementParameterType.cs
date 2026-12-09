using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.OperationalData.Entitys.Types.PIOrder_OP.Contracts;

/// <summary>
/// Represents the OrderOperationParameterRequirementParameterType value used by Opcenter.
/// </summary>
public class OrderOperationParameterRequirementParameterType
{
    /// <summary>
    /// The Opcenter ParameterNId input field. Maximum length: 255.
    /// </summary>
    public string ParameterNId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter ParameterDescription input field. Maximum length: 255.
    /// </summary>
    public string? ParameterDescription { get; set; }

    /// <summary>
    /// The Opcenter ParameterTargetValue input field. Maximum length: 255.
    /// </summary>
    public string ParameterTargetValue { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter ParameterType input field.
    /// </summary>
    public SupportedTypes ParameterType { get; set; }

    /// <summary>
    /// The Opcenter ParameterUoMNId input field. Maximum length: 255.
    /// </summary>
    public string? ParameterUoMNId { get; set; }

    /// <summary>
    /// The Opcenter ParameterName input field. Maximum length: 255.
    /// </summary>
    public string? ParameterName { get; set; }
}
