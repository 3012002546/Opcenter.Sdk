namespace Opcenter.Sdk.OperationalData.Entitys.Types.SistarDriver.Contracts;

/// <summary>
/// Represents the SistarSetParameter value used by Opcenter.
/// </summary>
public class SistarSetParameter
{
    /// <summary>
    /// The Opcenter DisplayName input field.
    /// </summary>
    public string? DisplayName { get; set; }

    /// <summary>
    /// The Opcenter Name input field.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The Opcenter Position input field.
    /// </summary>
    public int? Position { get; set; }

    /// <summary>
    /// The Opcenter SetPoint input field.
    /// </summary>
    public string? SetPoint { get; set; }

    /// <summary>
    /// The Opcenter SetPointId input field.
    /// </summary>
    public string? SetPointId { get; set; }
}
