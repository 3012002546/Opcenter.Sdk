namespace Opcenter.Sdk.OperationalData.Entitys.Types.WI_OP.Contracts;

/// <summary>
/// Represents the StepItemType value used by Opcenter.
/// </summary>
public class StepItemType
{
    /// <summary>
    /// The Opcenter Id input field.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// The Opcenter NId input field. Maximum length: 255.
    /// </summary>
    public string NId { get; set; } = string.Empty;
}
