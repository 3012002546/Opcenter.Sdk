using Opcenter.Sdk.Librarys.UDM_RF.Contracts;

namespace Opcenter.Sdk.Librarys.BPF_OP.Contracts;

/// <summary>
/// Represents the ContextUserFieldValueParameterType value used by Opcenter.
/// </summary>
public class ContextUserFieldValueParameterType
{
    /// <summary>
    /// The Opcenter ContextDefinitionNId input field. Maximum length: 255.
    /// </summary>
    public string ContextDefinitionNId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter UserFieldValues input field.
    /// </summary>
    public List<UserFieldValueParameterType>? UserFieldValues { get; set; }

    /// <summary>
    /// The Opcenter ContextNId input field. Maximum length: 255.
    /// </summary>
    public string? ContextNId { get; set; }
}
