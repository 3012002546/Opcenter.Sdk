namespace Opcenter.Sdk.MasterData.Entitys.Types.Scale.Contracts;

/// <summary>
/// Contains all important properties of a Scale configuration.
/// </summary>
public class Scale_ScaleConfiguration
{
    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? NId { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? LocationNId { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? EquipmentTypeNId { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public bool? IsFrozen { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? LevelNId { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public DateTimeOffset? CreatedOn { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public DateTimeOffset? LastUpdatedOn { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public bool? ToBeCleaned { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? ConnectAdapterName { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? ConnectChannelSource { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? ConnectChannelSourcePort { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? ScaleType { get; set; }

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string? AutomationNodeInstanceNId { get; set; }
}
