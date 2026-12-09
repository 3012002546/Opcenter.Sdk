namespace Opcenter.Sdk.OperationalData.Entitys.Types.SistarTask_OP.Contracts;

/// <summary>
/// Represents the SistarTaskGetParameter value used by Opcenter.
/// </summary>
public class SistarTaskGetParameter
{
    /// <summary>
    /// The Opcenter Name input field.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter SetPoint input field.
    /// </summary>
    public string? SetPoint { get; set; }

    /// <summary>
    /// The Opcenter ActualValue input field.
    /// </summary>
    public string? ActualValue { get; set; }
}
