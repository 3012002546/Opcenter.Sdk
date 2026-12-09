namespace Opcenter.Sdk.OperationalData.Entitys.Types.Sampling_OP.Contracts;

/// <summary>
/// Represents the InfoCardParameterType value used by Opcenter.
/// </summary>
public class InfoCardParameterType
{
    /// <summary>
    /// The Opcenter NId input field. Maximum length: 255.
    /// </summary>
    public string? NId { get; set; }

    /// <summary>
    /// The Opcenter Name input field. Maximum length: 255.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The Opcenter Description input field. Maximum length: 255.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The Opcenter InfoCardId input field. Maximum length: 255.
    /// </summary>
    public string? InfoCardId { get; set; }

    /// <summary>
    /// The Opcenter InfoCardNode input field. Maximum length: 255.
    /// </summary>
    public string? InfoCardNode { get; set; }

    /// <summary>
    /// The Opcenter InfoCardVersion input field. Maximum length: 255.
    /// </summary>
    public string? InfoCardVersion { get; set; }

    /// <summary>
    /// The Opcenter InfoFields input field.
    /// </summary>
    public List<InfoFieldParameterType>? InfoFields { get; set; }
}
