namespace Opcenter.Sdk.OperationalData.Entitys.Types.SistarDriver.Contracts;

/// <summary>
/// Represents the MoveIdentifier value used by Opcenter.
/// </summary>
public class MoveIdentifier
{
    /// <summary>
    /// The Opcenter MESBatchId input field.
    /// </summary>
    public string? MESBatchId { get; set; }

    /// <summary>
    /// The Opcenter SiteName input field.
    /// </summary>
    public string? SiteName { get; set; }

    /// <summary>
    /// The Opcenter SiteNo input field.
    /// </summary>
    public int? SiteNo { get; set; }

    /// <summary>
    /// The Opcenter AreaName input field.
    /// </summary>
    public string? AreaName { get; set; }

    /// <summary>
    /// The Opcenter AreaNo input field.
    /// </summary>
    public int? AreaNo { get; set; }

    /// <summary>
    /// The Opcenter RecCatName input field.
    /// </summary>
    public string? RecCatName { get; set; }

    /// <summary>
    /// The Opcenter RecCatNo input field.
    /// </summary>
    public int? RecCatNo { get; set; }

    /// <summary>
    /// The Opcenter BatchNo input field.
    /// </summary>
    public int? BatchNo { get; set; }

    /// <summary>
    /// The Opcenter OrderNo input field.
    /// </summary>
    public int? OrderNo { get; set; }

    /// <summary>
    /// The Opcenter Year input field.
    /// </summary>
    public int? Year { get; set; }

    /// <summary>
    /// The Opcenter BatchPcuId input field.
    /// </summary>
    public int? BatchPcuId { get; set; }

    /// <summary>
    /// The Opcenter BatchPcuName input field.
    /// </summary>
    public string? BatchPcuName { get; set; }

    /// <summary>
    /// The Opcenter UnitId input field.
    /// </summary>
    public int? UnitId { get; set; }

    /// <summary>
    /// The Opcenter UnitName input field.
    /// </summary>
    public string? UnitName { get; set; }
}
