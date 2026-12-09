namespace Opcenter.Sdk.OperationalData.Entitys.Types.UDM_RF.Contracts;

/// <summary>
/// Represents the ContainerUserFieldParameterType value used by Opcenter.
/// </summary>
public class ContainerUserFieldParameterType
{
    /// <summary>
    /// The Opcenter ContainerDefinitionNId input field. Maximum length: 255.
    /// </summary>
    public string ContainerDefinitionNId { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter ContainerNId input field. Maximum length: 255.
    /// </summary>
    public string? ContainerNId { get; set; }

    /// <summary>
    /// The Opcenter UserFieldValues input field.
    /// </summary>
    public List<UserFieldValueParameterType>? UserFieldValues { get; set; }
}
