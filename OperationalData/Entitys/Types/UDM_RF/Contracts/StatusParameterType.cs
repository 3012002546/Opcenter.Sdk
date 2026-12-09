namespace Opcenter.Sdk.OperationalData.Entitys.Types.UDM_RF.Contracts;

/// <summary>
/// Represents the StatusParameterType value used by Opcenter.
/// </summary>
public class StatusParameterType
{
    /// <summary>
    /// The Opcenter StatusDefinitionId input field.
    /// </summary>
    public Guid StatusDefinitionId { get; set; }

    /// <summary>
    /// The Opcenter Name input field. Maximum length: 255.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The Opcenter Description input field. Maximum length: 512.
    /// </summary>
    public string? Description { get; set; }
}
