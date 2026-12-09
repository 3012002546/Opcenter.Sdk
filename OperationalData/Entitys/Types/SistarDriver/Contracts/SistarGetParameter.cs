namespace Opcenter.Sdk.OperationalData.Entitys.Types.SistarDriver.Contracts;

/// <summary>
/// Represents the SistarGetParameter value used by Opcenter.
/// </summary>
public class SistarGetParameter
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

    /// <summary>
    /// The Opcenter HiValue input field.
    /// </summary>
    public string? HiValue { get; set; }

    /// <summary>
    /// The Opcenter HiValueId input field.
    /// </summary>
    public string? HiValueId { get; set; }

    /// <summary>
    /// The Opcenter LowValue input field.
    /// </summary>
    public string? LowValue { get; set; }

    /// <summary>
    /// The Opcenter LowValueId input field.
    /// </summary>
    public string? LowValueId { get; set; }

    /// <summary>
    /// The Opcenter ActualValue input field.
    /// </summary>
    public string? ActualValue { get; set; }

    /// <summary>
    /// The Opcenter ActualValueId input field.
    /// </summary>
    public string? ActualValueId { get; set; }

    /// <summary>
    /// The Opcenter Type input field.
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// The Opcenter EnumName input field.
    /// </summary>
    public string? EnumName { get; set; }

    /// <summary>
    /// The Opcenter PcuNo input field.
    /// </summary>
    public int? PcuNo { get; set; }

    /// <summary>
    /// The Opcenter TextTableReference input field.
    /// </summary>
    public string? TextTableReference { get; set; }

    /// <summary>
    /// The Opcenter UomName input field.
    /// </summary>
    public string? UomName { get; set; }

    /// <summary>
    /// The Opcenter UomId input field.
    /// </summary>
    public int? UomId { get; set; }

    /// <summary>
    /// The Opcenter LastModificationTime input field.
    /// </summary>
    public DateTimeOffset? LastModificationTime { get; set; }
}
