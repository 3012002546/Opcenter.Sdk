namespace Opcenter.Sdk.OperationalData.Entitys.Types.WI_OP.Contracts;

/// <summary>
/// Represents the StepItemValueType value used by Opcenter.
/// </summary>
public class StepItemValueType
{
    /// <summary>
    /// The Opcenter ItemId input field.
    /// </summary>
    public Guid ItemId { get; set; }

    /// <summary>
    /// The Opcenter ItemValue input field.
    /// </summary>
    public string ItemValue { get; set; } = string.Empty;
}
